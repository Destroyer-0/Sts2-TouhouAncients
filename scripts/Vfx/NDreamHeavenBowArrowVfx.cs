using System.Threading;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>天壤梦弓单根箭矢演出节点：复用原版愚者箭矢，支持品红换色与火焰尾迹，穿过目标点时触发命中信号并直线飞离屏幕。</summary>
public partial class NDreamHeavenBowArrowVfx : Node2D
{
    private const string ArrowTexturePath = "res://images/packed/fool/arrow.png";
    private const string ShootSfxPath = "event:/sfx/characters/fool/fool_shot";
    private const string MagentaShaderPath = "res://shaders/dream_heaven_bow_magenta.gdshader";

    private const float ScreenMargin = 220f;
    private const float DefaultSpeed = 4800f;
    private const float FlameParticleLifetime = 0.24f;
    private static readonly Vector2 ArrowScale = new(1.1f, 1.1f);

    private static GradientTexture2D? _flameDotTexture;

    private readonly TaskCompletionSource _impact = new();
    private readonly TaskCompletionSource _finished = new();

    private Vector2 _start;
    private Vector2 _end;
    private float _impactDistance;
    private float _totalDistance;
    private float _speed;
    private float _launchDelay;
    private bool _isMagenta;
    private bool _playSfx;
    private bool _hasLaunched;
    private bool _cancelled;

    private Sprite2D? _sprite;
    private Line2D? _outerTrail;
    private Line2D? _innerTrail;
    private GpuParticles2D? _flameParticles;
    private CancellationTokenSource? _cts;

    /// <summary>箭矢穿过目标点那一帧完成，供伤害结算对齐。</summary>
    public Task ImpactTask => _impact.Task;

    /// <summary>箭矢完全飞离屏幕外时完成。</summary>
    public Task FinishedTask => _finished.Task;

    /// <summary>在指定容器下生成一根竖直向上或向下的箭矢。</summary>
    public static NDreamHeavenBowArrowVfx? SpawnVertical(
        Node? container,
        Vector2 targetPos,
        bool upward,
        bool isMagenta = false,
        float launchDelay = 0f,
        bool playSfx = true,
        float speed = DefaultSpeed)
    {
        if (TestMode.IsOn || container == null || !GodotObject.IsInstanceValid(container))
            return null;

        Vector2 screenSize = GetScreenSize(container);
        Vector2 start = upward
            ? new Vector2(targetPos.X, screenSize.Y + ScreenMargin)
            : new Vector2(targetPos.X, -ScreenMargin);
        Vector2 end = upward
            ? new Vector2(targetPos.X, -ScreenMargin)
            : new Vector2(targetPos.X, screenSize.Y + ScreenMargin);

        return SpawnInternal(container, start, targetPos, end, isMagenta, launchDelay, playSfx, speed);
    }

    /// <summary>生成一根从屏幕下方按与向上 y 轴夹角穿过目标区域中心、再直线飞离屏幕的箭矢。</summary>
    public static NDreamHeavenBowArrowVfx? SpawnFromBelowAtAngle(
        Node? container,
        Vector2 targetCenter,
        float angleDegFromUp,
        float uniformPreImpactDist,
        bool isMagenta = false,
        float launchDelay = 0f,
        bool playSfx = true,
        float speed = DefaultSpeed)
    {
        if (TestMode.IsOn || container == null || !GodotObject.IsInstanceValid(container))
            return null;

        Vector2 screenSize = GetScreenSize(container);
        float rad = Mathf.DegToRad(angleDegFromUp);
        // 相对向上 y 轴 (0, -1) 顺时针旋转 angleDegFromUp
        Vector2 dir = new(Mathf.Sin(rad), -Mathf.Cos(rad));

        Vector2 start = targetCenter - dir * uniformPreImpactDist;
        float postDist = ComputeExitDistance(targetCenter, dir, screenSize);
        Vector2 end = targetCenter + dir * postDist;

        return SpawnInternal(container, start, targetCenter, end, isMagenta, launchDelay, playSfx, speed);
    }

    /// <summary>计算以 maxAbsAngleDeg 从屏幕下方飞抵 targetCenter 所需的统一击中前距离，保证不同角度下均从底边外起飞且命中间隔均匀。</summary>
    public static float ComputeUniformPreImpactDistance(Node? container, Vector2 targetCenter, float maxAbsAngleDeg)
    {
        Vector2 screenSize = GetScreenSize(container);
        float dyDown = Mathf.Max(200f, screenSize.Y + ScreenMargin - targetCenter.Y);
        float cos = Mathf.Max(0.2f, Mathf.Cos(Mathf.DegToRad(maxAbsAngleDeg)));
        return dyDown / cos;
    }

    /// <summary>若箭矢仍处于发射前延迟中则立即取消并回收；已发射的箭矢保持飞离屏幕。</summary>
    public void CancelIfNotLaunched()
    {
        if (_hasLaunched || _cancelled)
            return;

        _cancelled = true;
        _cts?.Cancel();
        _impact.TrySetResult();
        _finished.TrySetResult();
        if (GodotObject.IsInstanceValid(this))
        {
            this.QueueFreeSafely();
        }
    }

    private static NDreamHeavenBowArrowVfx? SpawnInternal(
        Node container,
        Vector2 start,
        Vector2 targetPos,
        Vector2 end,
        bool isMagenta,
        float launchDelay,
        bool playSfx,
        float speed)
    {
        if (!ResourceLoader.Exists(ArrowTexturePath))
            return null;

        Texture2D? texture = ResourceLoader.Load<Texture2D>(ArrowTexturePath, null, ResourceLoader.CacheMode.Reuse);
        if (texture == null)
            return null;

        Vector2 delta = end - start;
        float totalDist = delta.Length();
        if (totalDist < 1f)
            return null;

        Vector2 dir = delta / totalDist;
        float impactDist = Mathf.Clamp((targetPos - start).Dot(dir), 0f, totalDist);

        NDreamHeavenBowArrowVfx vfx = new()
        {
            _start = start,
            _end = end,
            _impactDistance = impactDist,
            _totalDistance = totalDist,
            _speed = Mathf.Max(100f, speed),
            _launchDelay = Mathf.Max(0f, launchDelay),
            _isMagenta = isMagenta,
            _playSfx = playSfx,
            Visible = false,
            ZIndex = 0
        };

        vfx.BuildVisuals(texture, dir);
        container.AddChildSafely(vfx);
        vfx.GlobalPosition = start;
        return vfx;
    }

    public override void _Ready()
    {
        GlobalPosition = _start;
        TaskHelper.RunSafely(FlyAsync());
    }

    public override void _ExitTree()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
        // 提前销毁时放行等待方，避免战斗流程卡住
        _impact.TrySetResult();
        _finished.TrySetResult();
    }

    private void BuildVisuals(Texture2D texture, Vector2 dir)
    {
        // 原图箭头朝正下 (+Y，即 +π/2)，减去 π/2 对齐飞行方向
        Rotation = dir.Angle() - Mathf.Pi * 0.5f;

        CanvasItemMaterial addMat = new() { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };

        if (_isMagenta)
        {
            _outerTrail = CreateTrailLine(
                length: 340f,
                width: 34f,
                gradient: CreateGradient(
                    (0f, new Color(1f, 0.32f, 0.82f, 0.92f)),
                    (0.35f, new Color(0.95f, 0.08f, 0.62f, 0.72f)),
                    (0.75f, new Color(0.58f, 0.02f, 0.52f, 0.32f)),
                    (1f, new Color(0.45f, 0f, 0.45f, 0f))),
                material: addMat);
            AddChild(_outerTrail);

            _innerTrail = CreateTrailLine(
                length: 230f,
                width: 14f,
                gradient: CreateGradient(
                    (0f, new Color(1f, 0.86f, 0.96f, 0.95f)),
                    (0.5f, new Color(1f, 0.35f, 0.82f, 0.55f)),
                    (1f, new Color(0.9f, 0.1f, 0.65f, 0f))),
                material: addMat);
            AddChild(_innerTrail);

            _flameParticles = CreateMagentaFlameParticles(addMat);
            AddChild(_flameParticles);
        }
        else
        {
            _outerTrail = CreateTrailLine(
                length: 250f,
                width: 18f,
                gradient: CreateGradient(
                    (0f, new Color(0.78f, 1f, 0.35f, 0.65f)),
                    (0.55f, new Color(0.45f, 0.92f, 0.25f, 0.28f)),
                    (1f, new Color(0.35f, 0.85f, 0.2f, 0f))),
                material: addMat);
            AddChild(_outerTrail);
        }

        _sprite = new Sprite2D
        {
            Texture = texture,
            Scale = ArrowScale
        };
        if (_isMagenta && ResourceLoader.Exists(MagentaShaderPath)
            && ResourceLoader.Load<Shader>(MagentaShaderPath, null, ResourceLoader.CacheMode.Reuse) is { } shader)
        {
            _sprite.Material = new ShaderMaterial { Shader = shader };
        }
        AddChild(_sprite);
    }

    private async Task FlyAsync()
    {
        if (_cancelled)
            return;

        var cts = new CancellationTokenSource();
        _cts = cts;

        if (_launchDelay > 0f)
        {
            await Cmd.Wait(_launchDelay, cts.Token);
            if (cts.IsCancellationRequested || !GodotObject.IsInstanceValid(this))
                return;
        }

        _hasLaunched = true;
        Visible = true;
        if (_flameParticles != null)
        {
            _flameParticles.Emitting = true;
        }

        if (_playSfx)
        {
            SfxCmd.Play(ShootSfxPath);
        }

        float traveled = 0f;
        bool impacted = false;
        Vector2 dir = (_end - _start) / _totalDistance;

        while (traveled < _totalDistance && !cts.IsCancellationRequested)
        {
            float delta = await this.AwaitProcessFrame(cts.Token);
            if (cts.IsCancellationRequested || !GodotObject.IsInstanceValid(this))
                return;

            traveled = Mathf.Min(_totalDistance, traveled + _speed * delta);
            GlobalPosition = _start + dir * traveled;

            if (!impacted && traveled >= _impactDistance)
            {
                impacted = true;
                _impact.TrySetResult();
            }
        }

        if (cts.IsCancellationRequested || !GodotObject.IsInstanceValid(this))
            return;

        if (!impacted)
        {
            _impact.TrySetResult();
        }
        _finished.TrySetResult();

        if (_flameParticles != null)
        {
            // 箭体飞出后保留火焰尾迹自然消散再释放
            if (_sprite != null) _sprite.Visible = false;
            if (_outerTrail != null) _outerTrail.Visible = false;
            if (_innerTrail != null) _innerTrail.Visible = false;
            _flameParticles.Emitting = false;
            await Cmd.Wait(FlameParticleLifetime + 0.05f, cts.Token);
        }

        if (GodotObject.IsInstanceValid(this))
        {
            this.QueueFreeSafely();
        }
    }

    private static Line2D CreateTrailLine(float length, float width, Gradient gradient, CanvasItemMaterial material)
    {
        Curve widthCurve = new();
        widthCurve.AddPoint(new Vector2(0f, 1f));
        widthCurve.AddPoint(new Vector2(0.35f, 0.72f));
        widthCurve.AddPoint(new Vector2(1f, 0f));

        return new Line2D
        {
            Points = [new Vector2(0f, 45f), new Vector2(0f, -length * 0.35f), new Vector2(0f, -length)],
            Width = width,
            WidthCurve = widthCurve,
            Gradient = gradient,
            BeginCapMode = Line2D.LineCapMode.Round,
            EndCapMode = Line2D.LineCapMode.None,
            Material = material
        };
    }

    private static GpuParticles2D CreateMagentaFlameParticles(CanvasItemMaterial material)
    {
        Gradient colorGradient = CreateGradient(
            (0f, new Color(1f, 0.78f, 0.94f, 0.95f)),
            (0.3f, new Color(1f, 0.16f, 0.72f, 0.85f)),
            (0.75f, new Color(0.65f, 0.02f, 0.55f, 0.4f)),
            (1f, new Color(0.35f, 0f, 0.42f, 0f)));

        ParticleProcessMaterial processMat = new()
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box,
            EmissionBoxExtents = new Vector3(14f, 95f, 0f),
            Direction = new Vector3(0f, -1f, 0f),
            Spread = 28f,
            InitialVelocityMin = 90f,
            InitialVelocityMax = 260f,
            Gravity = Vector3.Zero,
            DampingMin = 120f,
            DampingMax = 220f,
            ScaleMin = 0.45f,
            ScaleMax = 1.15f,
            ColorRamp = new GradientTexture1D { Gradient = colorGradient }
        };

        return new GpuParticles2D
        {
            Position = new Vector2(0f, -35f),
            Amount = 28,
            Lifetime = FlameParticleLifetime,
            LocalCoords = false,
            Emitting = false,
            Texture = GetFlameDotTexture(),
            Material = material,
            ProcessMaterial = processMat
        };
    }

    private static GradientTexture2D GetFlameDotTexture()
    {
        if (_flameDotTexture != null && GodotObject.IsInstanceValid(_flameDotTexture))
            return _flameDotTexture;

        _flameDotTexture = new GradientTexture2D
        {
            Width = 32,
            Height = 32,
            Fill = GradientTexture2D.FillEnum.Radial,
            FillFrom = new Vector2(0.5f, 0.5f),
            FillTo = new Vector2(0.5f, 0f),
            Gradient = CreateGradient(
                (0f, new Color(1f, 1f, 1f, 1f)),
                (0.45f, new Color(1f, 0.85f, 0.95f, 0.7f)),
                (1f, new Color(1f, 0.2f, 0.7f, 0f)))
        };
        return _flameDotTexture;
    }

    private static Gradient CreateGradient(params (float Offset, Color Color)[] stops)
    {
        Gradient g = new();
        // 新建 Gradient 自带 0 与 1 两个默认点，直接重设偏移与颜色数组避免残留黑点
        float[] offsets = new float[stops.Length];
        Color[] colors = new Color[stops.Length];
        for (int i = 0; i < stops.Length; i++)
        {
            offsets[i] = stops[i].Offset;
            colors[i] = stops[i].Color;
        }
        g.Offsets = offsets;
        g.Colors = colors;
        return g;
    }

    private static Vector2 GetScreenSize(Node? node)
    {
        if (NGame.Instance != null && GodotObject.IsInstanceValid(NGame.Instance))
            return NGame.Instance.GetViewportRect().Size;

        if (node is CanvasItem ci && GodotObject.IsInstanceValid(ci))
            return ci.GetViewportRect().Size;

        return new Vector2(1920f, 1080f);
    }

    private static float ComputeExitDistance(Vector2 origin, Vector2 dir, Vector2 screenSize)
    {
        float dist = float.PositiveInfinity;

        if (dir.Y < -0.001f)
        {
            dist = Mathf.Min(dist, (-ScreenMargin - origin.Y) / dir.Y);
        }
        else if (dir.Y > 0.001f)
        {
            dist = Mathf.Min(dist, (screenSize.Y + ScreenMargin - origin.Y) / dir.Y);
        }

        if (dir.X < -0.001f)
        {
            dist = Mathf.Min(dist, (-ScreenMargin - origin.X) / dir.X);
        }
        else if (dir.X > 0.001f)
        {
            dist = Mathf.Min(dist, (screenSize.X + ScreenMargin - origin.X) / dir.X);
        }

        return float.IsFinite(dist) ? Mathf.Max(200f, dist) : 1400f;
    }
}
