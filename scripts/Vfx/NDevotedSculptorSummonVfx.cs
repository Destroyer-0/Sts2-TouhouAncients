using System;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 贝子「宇宙冷漠」召唤的数字化全息「虔诚雕刻师」演出（无血条，位于贝子身后）：
/// 从下至上扫描入场 → 播一次「禁忌唱诵」骨骼动作 + 音效与粒子 → 像素颗粒溶解消失。
/// </summary>
public partial class NDevotedSculptorSummonVfx : Node2D
{
    private const string SculptorVisualsPath = "res://scenes/creature_visuals/devoted_sculptor.tscn";
    private const string HoloShaderPath = "res://shaders/mirage_sculptor_holo.gdshader";
    private const string CastSfxPath = "event:/sfx/enemy/enemy_attacks/devoted_sculptor/devoted_sculptor_cast";

    private const string IdleAnim = "idle_loop";
    private const string CastAnim = "cast";

    private const int SpineReadyMaxFrames = 24;
    private const float ScanInSeconds = 0.55f;
    private const float DissolveSeconds = 0.72f;
    private const float ParticleTailSeconds = 0.45f;
    private const float DefaultCastDuration = 1.2f;

    private static readonly StringName ParamBoundsTopUv = new("bounds_top_uv");
    private static readonly StringName ParamBoundsBottomUv = new("bounds_bottom_uv");
    private static readonly StringName ParamScanProgress = new("scan_progress");
    private static readonly StringName ParamDissolveProgress = new("dissolve_progress");
    private static readonly StringName ParamEffectScale = new("effect_scale");

    private CanvasGroup? _holoGroup;
    private ShaderMaterial? _holoMaterial;
    private NCreatureVisuals? _sculptorVisuals;
    private MegaSprite? _spine;

    private float _localTopY = -410f;
    private float _localBottomY = 10f;
    private float _localHalfWidth = 140f;
    private bool _disposed;

    private static bool Available => !TestMode.IsOn
        && SaveManager.Instance.PrefsSave.FastMode != FastModeType.Instant
        && NCombatRoom.Instance?.BackCombatVfxContainer != null;

    /// <summary>在贝子身后创建全息虔诚雕刻师（初始处于扫描进度 0，待调用 <see cref="SummonAsync"/>）。</summary>
    public static NDevotedSculptorSummonVfx? CreateBehind(Creature caster)
    {
        if (!Available) return null;

        NCombatRoom room = NCombatRoom.Instance!;
        NCreature? casterNode = room.GetCreatureNode(caster);
        if (casterNode == null || !GodotObject.IsInstanceValid(casterNode)) return null;

        if (!ResourceLoader.Exists(SculptorVisualsPath))
        {
            Log.Error($"[TouhouAncients] 找不到虔诚雕刻师视觉场景：{SculptorVisualsPath}");
            return null;
        }

        Shader? shader = ResourceLoader.Load<Shader>(HoloShaderPath);
        if (shader == null)
        {
            Log.Error($"[TouhouAncients] 找不到雕刻师全息着色器：{HoloShaderPath}");
            return null;
        }

        Control container = room.BackCombatVfxContainer;
        var vfx = new NDevotedSculptorSummonVfx
        {
            Name = "DevotedSculptorSummonVfx",
            ZIndex = 0,
        };

        // 挂在 BackCombatVfxContainer 末尾：位于背景滤镜（index 0）之上、EnemyContainer（贝子）之后
        container.AddChild(vfx);
        // 站位略偏贝子后上方，使高大的雕刻师身躯能清晰浮现在贝子身后
        Vector2 casterPos = casterNode.GlobalPosition;
        vfx.GlobalPosition = casterPos + new Vector2(56f, -38f);
        vfx.Scale = Vector2.One * 1.05f;

        if (!vfx.SetupVisuals(shader))
        {
            vfx.QueueFreeSafely();
            return null;
        }

        return vfx;
    }

    public override void _Process(double delta)
    {
        UpdateBoundsUniforms();
    }

    public override void _ExitTree()
    {
        _disposed = true;
    }

    /// <summary>等待骨骼就绪并从下至上数字化扫描显现。</summary>
    public async Task SummonAsync()
    {
        if (!IsAlive()) return;

        await WaitAndPoseIdleAsync();
        if (!IsAlive()) return;

        UpdateBoundsUniforms();
        if (_holoGroup != null) _holoGroup.Visible = true;

        await DriveShaderParamAsync(ParamScanProgress, 0f, 1.15f, ScanInSeconds, easeOut: true);
    }

    /// <summary>播放一次原版「禁忌唱诵」骨骼动作、施法音效及自带发声粒子。</summary>
    public async Task PlayForbiddenIncantationAsync()
    {
        if (!IsAlive()) return;

        SfxCmd.Play(CastSfxPath);

        float duration = DefaultCastDuration;
        if (_spine != null && _spine.TryGetAnimationState() is { } state)
        {
            try
            {
                state.SetAnimation(CastAnim, loop: false);
                state.AddAnimation(IdleAnim, delay: 0f, loop: true);
                if (state.GetCurrentAnimationDuration() is > 0.1f and var animDur)
                {
                    duration = Mathf.Clamp(animDur, 0.6f, 2.5f);
                }
            }
            catch (Exception ex)
            {
                GD.PushWarning($"NDevotedSculptorSummonVfx: 播放 cast 动画失败：{ex.Message}");
            }
        }

        await WaitScaledOrFramesAsync(duration);
    }

    /// <summary>像素块化溶解 + 方形像素粒子飘散消失，结束后自动销毁。</summary>
    public async Task DissolveAndFreeAsync()
    {
        try
        {
            if (!IsAlive()) return;

            GpuParticles2D particles = CreatePixelDissolveParticles();
            AddChild(particles);
            particles.Restart();

            await DriveShaderParamAsync(ParamDissolveProgress, 0f, 1f, DissolveSeconds, easeOut: false);

            if (_holoGroup != null && GodotObject.IsInstanceValid(_holoGroup))
            {
                _holoGroup.Visible = false;
            }

            await WaitScaledOrFramesAsync(ParticleTailSeconds);
        }
        finally
        {
            if (GodotObject.IsInstanceValid(this))
            {
                this.QueueFreeSafely();
            }
        }
    }

    private bool SetupVisuals(Shader shader)
    {
        NCreatureVisuals visuals;
        try
        {
            visuals = PreloadManager.Cache.GetScene(SculptorVisualsPath)
                .Instantiate<NCreatureVisuals>(PackedScene.GenEditState.Disabled);
        }
        catch (Exception ex)
        {
            Log.Error($"[TouhouAncients] 实例化虔诚雕刻师视觉失败：{ex.Message}");
            return false;
        }

        visuals.Position = Vector2.Zero;
        _sculptorVisuals = visuals;

        _holoMaterial = new ShaderMaterial { Shader = shader };
        _holoMaterial.SetShaderParameter(ParamScanProgress, 0f);
        _holoMaterial.SetShaderParameter(ParamDissolveProgress, 0f);
        _holoMaterial.SetShaderParameter(ParamEffectScale, GetMeanGlobalScale());

        _holoGroup = new CanvasGroup
        {
            Name = "SculptorHoloGroup",
            Material = _holoMaterial,
            FitMargin = 260f,
            ClearMargin = 260f,
            Visible = false,
            ZIndex = 0,
        };
        _holoGroup.AddChild(visuals);
        AddChild(_holoGroup);

        if (visuals.Bounds != null && GodotObject.IsInstanceValid(visuals.Bounds))
        {
            Rect2 rect = visuals.Bounds.GetRect();
            if (rect.Size.Y > 40f)
            {
                _localTopY = rect.Position.Y - 24f;
                _localBottomY = rect.End.Y + 12f;
                _localHalfWidth = Mathf.Max(80f, rect.Size.X * 0.5f);
            }
        }

        if (visuals.GetCurrentBody() is { } body && body.GetClass() == "SpineSprite")
        {
            _spine = visuals.SpineBody ?? new MegaSprite(body);
        }

        UpdateBoundsUniforms();
        return true;
    }

    private async Task WaitAndPoseIdleAsync()
    {
        if (_spine == null) return;
        SceneTree? tree = GetTree();
        if (tree == null) return;

        for (int i = 0; i < SpineReadyMaxFrames; i++)
        {
            if (!IsAlive()) return;
            if (_spine.IsAnimationStateReady()) break;
            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }

        try
        {
            if (_spine.TryGetAnimationState() is { } state)
            {
                state.SetAnimation(IdleAnim, loop: true);
                state.Update(0f);
                if (_spine.GetSkeleton() is { } skeleton)
                {
                    state.Apply(skeleton);
                }
            }
        }
        catch (Exception ex)
        {
            GD.PushWarning($"NDevotedSculptorSummonVfx: 初始化 idle_loop 失败：{ex.Message}");
        }
    }

    private void UpdateBoundsUniforms()
    {
        if (_holoMaterial == null || !GodotObject.IsInstanceValid(_holoMaterial)) return;
        Viewport? vp = GetViewport();
        if (vp == null) return;

        float screenH = Mathf.Max(1f, vp.GetVisibleRect().Size.Y);
        Transform2D xform = GetGlobalTransformWithCanvas();
        float topY = (xform * new Vector2(0f, _localTopY)).Y / screenH;
        float bottomY = (xform * new Vector2(0f, _localBottomY)).Y / screenH;

        _holoMaterial.SetShaderParameter(ParamBoundsTopUv, Mathf.Min(topY, bottomY - 0.01f));
        _holoMaterial.SetShaderParameter(ParamBoundsBottomUv, Mathf.Max(bottomY, topY + 0.01f));
        _holoMaterial.SetShaderParameter(ParamEffectScale, GetMeanGlobalScale());
    }

    private GpuParticles2D CreatePixelDissolveParticles()
    {
        // 生成纯白 6x6 方形像素纹理，保证像素颗粒棱角分明
        Image img = Image.CreateEmpty(6, 6, false, Image.Format.Rgba8);
        img.Fill(Colors.White);
        ImageTexture pixelTex = ImageTexture.CreateFromImage(img);

        var gradient = new Gradient();
        gradient.Offsets = [0f, 0.28f, 0.72f, 1f];
        gradient.Colors =
        [
            new Color(0.88f, 1.00f, 0.96f, 1.0f),
            new Color(0.26f, 0.96f, 0.86f, 0.95f),
            new Color(1.00f, 0.36f, 0.82f, 0.72f),
            new Color(0.45f, 0.30f, 1.00f, 0.0f),
        ];

        var scaleCurve = new Curve();
        scaleCurve.AddPoint(new Vector2(0f, 1.1f));
        scaleCurve.AddPoint(new Vector2(0.55f, 0.85f));
        scaleCurve.AddPoint(new Vector2(1f, 0.1f));

        float height = Mathf.Max(120f, _localBottomY - _localTopY);
        var procMat = new ParticleProcessMaterial
        {
            EmissionShape = ParticleProcessMaterial.EmissionShapeEnum.Box,
            EmissionBoxExtents = new Vector3(_localHalfWidth * 0.78f, height * 0.45f, 0f),
            Direction = new Vector3(0f, -1f, 0f),
            Spread = 58f,
            InitialVelocityMin = 55f,
            InitialVelocityMax = 185f,
            Gravity = new Vector3(0f, -65f, 0f),
            DampingMin = 20f,
            DampingMax = 55f,
            ScaleMin = 0.85f,
            ScaleMax = 2.4f,
            ScaleCurve = new CurveTexture { Curve = scaleCurve },
            ColorRamp = new GradientTexture1D { Gradient = gradient },
            HueVariationMin = -0.05f,
            HueVariationMax = 0.08f,
        };

        return new GpuParticles2D
        {
            Name = "PixelDissolveParticles",
            Position = new Vector2(0f, (_localTopY + _localBottomY) * 0.5f),
            Texture = pixelTex,
            Amount = 140,
            Lifetime = 0.85,
            Explosiveness = 0.35f,
            Randomness = 0.45f,
            OneShot = true,
            Emitting = false,
            LocalCoords = true,
            ProcessMaterial = procMat,
            TextureFilter = TextureFilterEnum.Nearest,
            ZIndex = 1,
        };
    }

    private async Task DriveShaderParamAsync(StringName param, float from, float to, float seconds, bool easeOut)
    {
        float elapsed = 0f;
        while (elapsed < seconds)
        {
            if (!IsAlive()) return;
            float delta;
            try
            {
                delta = await this.AwaitProcessFrame();
            }
            catch (Exception ex) when (ex is OperationCanceledException or TaskCanceledException)
            {
                return;
            }

            elapsed += delta;
            float t = Mathf.Clamp(elapsed / seconds, 0f, 1f);
            float k = easeOut ? 1f - (1f - t) * (1f - t) : t * t;
            _holoMaterial?.SetShaderParameter(param, Mathf.Lerp(from, to, k));
        }

        if (IsAlive())
        {
            _holoMaterial?.SetShaderParameter(param, to);
        }
    }

    private async Task WaitScaledOrFramesAsync(float seconds)
    {
        float elapsed = 0f;
        while (elapsed < seconds)
        {
            if (!IsAlive()) return;
            try
            {
                elapsed += await this.AwaitProcessFrame();
            }
            catch (Exception ex) when (ex is OperationCanceledException or TaskCanceledException)
            {
                return;
            }
        }
    }

    private float GetMeanGlobalScale()
    {
        Vector2 gs = GlobalScale;
        return Mathf.Max((Mathf.Abs(gs.X) + Mathf.Abs(gs.Y)) * 0.5f, 0.15f);
    }

    private bool IsAlive() => !_disposed && GodotObject.IsInstanceValid(this);
}
