using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 灵梦「梦想天生」的六色光球轰炸：召出红橙黄绿蓝紫六颗光球环绕施术者旋转 1.5 秒，
/// 随后齐射落点并逐颗爆炸（震屏）；命中后光球停在落点渐隐，拖尾尾端继续前推追上头部后消失。
/// 怪物版落点重叠；卡牌版可传散布/正弦弹道/错开落地，用 <see cref="WaitOrbLandedAsync"/> 逐颗结算伤害。
/// 挂载在 res://images/sprite/reimu/reimu_orb_barrage.tscn 根节点。
/// </summary>
public partial class NReimuOrbBarrageVfx : Node2D
{
    /// <summary>场景内部路径（相对 res:// 的完整路径，不走 SceneHelper 的 scenes/ 前缀）。</summary>
    public const string ScenePath = "res://images/sprite/reimu/reimu_orb_barrage.tscn";

    /// <summary>环绕半径（像素）。</summary>
    private const float OrbitRadius = 270f;

    /// <summary>纵向压扁系数，让六边形看起来是斜躺的环。</summary>
    private const float OrbitSquash = 1f;

    protected const float GrowSeconds = 0.4f;
    protected const float SpinSeconds = 1.25f;
    private const float FlySeconds = 0.25f;
    private const float SpinSpeedDegrees = 220f;

    /// <summary>光球终态缩放（生长阶段从 0 缓入到这个值）。</summary>
    private const float OrbScale = 2.2f;

    /// <summary>命中后光球与拖尾的同步渐隐时长（秒）。</summary>
    private const float ImpactFadeSeconds = 0.3f;

    private static readonly Color[] OrbColors =
    {
        new(1f, 0.15f, 0.15f), // 红
        new(1f, 0.55f, 0.1f),  // 橙
        new(1f, 0.95f, 0.2f),  // 黄
        new(0.2f, 0.95f, 0.35f), // 绿
        new(0.25f, 0.6f, 1f),  // 蓝
        new(0.75f, 0.35f, 1f), // 紫
    };

    private readonly List<Sprite2D> _orbs = new();

    /// <summary>与 <see cref="_orbs"/> 一一对应的彗尾（Line2D + shaders/trail_main.png 拉伸）。</summary>
    private readonly List<Line2D> _trails = new();

    /// <summary>上一帧位置，用来判断是否真的在动。</summary>
    private readonly List<Vector2> _lastPositions = new();

    /// <summary>彗尾保留的点数：越多越长；按帧推点，长度跟速度走。</summary>
    private const int TrailPointCount = 18;

    /// <summary>速度低于此值（像素/秒）视为静止，不推点（生长阶段六球挤在原点）。</summary>
    private const float TrailMinSpeed = 60f;

    private CancellationTokenSource? _cts;

    private Vector2 _source;

    private Vector2 _target;

    /// <summary>落点相对目标的横向/纵向散布半宽（像素）。</summary>
    private float _spreadX;

    private float _spreadY;

    /// <summary>飞行途中的正弦弧线幅度（像素），0 为直线。</summary>
    private float _curveAmplitude;

    /// <summary>相邻光球起飞/落地的错开间隔（秒），0 为齐射。</summary>
    private float _staggerSeconds;

    /// <summary>召出 + 环绕的总时长（秒），默认 1.9s。</summary>
    private float _orbitSeconds = GrowSeconds + SpinSeconds;

    /// <summary>环绕当前角度与半径，齐射期间留给未发射的球继续旋转。</summary>
    private float _spinAngle;

    private float _orbitRadius;

    /// <summary>每颗光球落地信号，供调用方按落地顺序逐段结算。</summary>
    private readonly List<TaskCompletionSource> _landed = new();

    /// <summary>命中后已渐隐的秒数；&lt;0 表示尚未命中。</summary>
    private readonly List<float> _impactElapsed = new();

    /// <summary>命中后尾端的前推速度（像素/秒），按命中瞬间拖尾长度均摊到渐隐时长。</summary>
    private readonly List<float> _trailRetractSpeed = new();

    private readonly List<bool> _impactSettled = new();

    /// <summary>已爆开的落点，避免同点重复播爆炸（怪物版六球同点）。</summary>
    private readonly HashSet<Vector2I> _exploded = new();

    /// <summary>光球开始齐射（发射瞬间）的回调，供施术者切施法姿态。</summary>
    public Action? VolleyStarting { get; set; }

    protected virtual bool IsPlaybackPaused => false;

    /// <summary>
    /// 创建光球轰炸特效，起点为施术者、终点为受击目标位置。
    /// 散布/弧线/错开落地均留默认值时与怪物版表现一致。
    /// </summary>
    public static NReimuOrbBarrageVfx? Create(
        Vector2 source,
        Vector2 target,
        float spreadX = 0f,
        float spreadY = 0f,
        float curveAmplitude = 0f,
        float staggerSeconds = 0f,
        float orbitSeconds = GrowSeconds + SpinSeconds)
    {
        if (TestMode.IsOn)
        {
            return null;
        }

        NReimuOrbBarrageVfx vfx = PreloadManager.Cache.GetScene(ScenePath)
            .Instantiate<NReimuOrbBarrageVfx>(PackedScene.GenEditState.Disabled);
        vfx.Initialize(source, target, spreadX, spreadY, curveAmplitude, staggerSeconds, orbitSeconds);
        return vfx;
    }

    protected void Initialize(
        Vector2 source,
        Vector2 target,
        float spreadX,
        float spreadY,
        float curveAmplitude,
        float staggerSeconds,
        float orbitSeconds)
    {
        _source = source;
        _target = target;
        _spreadX = spreadX;
        _spreadY = spreadY;
        _curveAmplitude = curveAmplitude;
        _staggerSeconds = staggerSeconds;
        _orbitSeconds = Mathf.Max(0f, orbitSeconds);
    }

    /// <summary>等待第 index 颗光球落地；索引越界时立即完成。</summary>
    public Task WaitOrbLandedAsync(int index) =>
        index >= 0 && index < _landed.Count ? _landed[index].Task : Task.CompletedTask;

    public override void _Ready()
    {
        GlobalPosition = _source;
        CollectOrbs();
    }

    public override void _ExitTree()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        // 特效中途被清掉时放行等待方，避免卡牌结算一直挂起
        CompleteRemainingLandings();
    }

    /// <summary>依次播放：召出并环绕 → 齐射 → 全部落点爆炸。最后一颗命中即返回。</summary>
    public async Task PlayAsync()
    {
        var cts = new CancellationTokenSource();
        _cts = cts;

        await GatherAndSpinAsync(cts.Token);
        if (cts.IsCancellationRequested)
            return;

        VolleyStarting?.Invoke();

        await FlyToTargetAsync(cts.Token);
        if (cts.IsCancellationRequested)
            return;

        NGame.Instance?.ScreenShake(ShakeStrength.TooMuch, ShakeDuration.Short);
        // 各球命中后已在自行淡出，这里只等收尾销毁，不阻塞调用方结算伤害
        _ = TaskHelper.RunSafely(FadeAndFreeAsync(cts.Token));
    }

    /// <summary>从场景取 Orb0~5 及同名彗尾并上色（数量固定 6，颜色随槽位）。</summary>
    private void CollectOrbs()
    {
        for (int i = 0; i < OrbColors.Length; i++)
        {
            if (GetNodeOrNull<Sprite2D>($"Orb{i}") is not { } orb
                || GetNodeOrNull<Line2D>($"Trail{i}") is not { } trail)
            {
                continue;
            }

            orb.Modulate = OrbColors[i];
            trail.Modulate = OrbColors[i];
            trail.ClearPoints();
            _orbs.Add(orb);
            _trails.Add(trail);
            _lastPositions.Add(orb.Position);
            _landed.Add(new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously));
            _impactElapsed.Add(-1f);
            _trailRetractSpeed.Add(0f);
            _impactSettled.Add(false);
        }
    }

    /// <summary>
    /// 最新位置追加到末尾、最旧点从 index 0 删。头部点直接放在光球中心，
    /// 贴图圆头自然落在光球中心（前推反而会让头部偏到光球前方）。
    /// </summary>
    private void UpdateTrail(int index, Vector2 position, float delta)
    {
        Vector2 previous = _lastPositions[index];
        _lastPositions[index] = position;

        if (delta <= 0f || (position - previous).Length() / delta < TrailMinSpeed)
        {
            return;
        }

        Line2D trail = _trails[index];
        trail.AddPoint(position);
        while (trail.GetPointCount() > TrailPointCount)
        {
            trail.RemovePoint(0);
        }
    }

    /// <summary>环绕阶段：半径与缩放缓入，角度按帧累加，总时长由 <see cref="_orbitSeconds"/> 决定。</summary>
    private async Task GatherAndSpinAsync(CancellationToken token)
    {
        double elapsed = 0.0;
        float spin = 0f;
        float total = _orbitSeconds;
        float growSeconds = Mathf.Min(GrowSeconds, total);

        while (elapsed < total && !token.IsCancellationRequested)
        {
            float delta = await this.AwaitProcessFrame();
            if (IsPlaybackPaused)
            {
                continue;
            }

            elapsed += delta;
            spin += Mathf.DegToRad(SpinSpeedDegrees) * delta;

            float grow = growSeconds <= 0f ? 1f : Mathf.Clamp((float)elapsed / growSeconds, 0f, 1f);
            float radius = OrbitRadius * Mathf.Sin(grow * Mathf.Pi * 0.5f);
            _spinAngle = spin;
            _orbitRadius = radius;

            for (int i = 0; i < _orbs.Count; i++)
            {
                float angle = spin + i * Mathf.Tau / _orbs.Count;
                Vector2 offset = new(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius * OrbitSquash);
                _orbs[i].Position = offset;
                _orbs[i].Scale = Vector2.One * (OrbScale * grow);
                UpdateTrail(i, offset, delta);
            }
        }
    }

    /// <summary>
    /// 齐射阶段：轮到起飞的球沿正弦弧线飞向各自落点，落地即爆炸并放行落地信号；
    /// 尚未轮到（错开间隔内）的球继续绕圆心旋转，不再定格。
    /// </summary>
    private async Task FlyToTargetAsync(CancellationToken token)
    {
        Vector2 targetLocal = _target - GlobalPosition;
        int count = _orbs.Count;
        Vector2[] starts = new Vector2[count];
        Vector2[] ends = new Vector2[count];
        Vector2[] normals = new Vector2[count];
        bool[] launched = new bool[count];
        float spin = _spinAngle;
        float spinSpeed = Mathf.DegToRad(SpinSpeedDegrees);

        double total = FlySeconds + Mathf.Max(0, count - 1) * _staggerSeconds;
        double elapsed = 0.0;
        while (elapsed < total && !token.IsCancellationRequested)
        {
            float delta = await this.AwaitProcessFrame();
            if (IsPlaybackPaused)
            {
                continue;
            }

            elapsed += delta;
            spin += spinSpeed * delta;

            for (int i = 0; i < count; i++)
            {
                // 已命中的球交给 _Process 边前冲边淡出，这里不再定位
                if (_impactElapsed[i] >= 0f)
                {
                    continue;
                }

                float t = Mathf.Clamp((float)((elapsed - i * _staggerSeconds) / FlySeconds), 0f, 1f);
                if (t <= 0f)
                {
                    float angle = spin + i * Mathf.Tau / count;
                    Vector2 orbit = new(Mathf.Cos(angle) * _orbitRadius, Mathf.Sin(angle) * _orbitRadius * OrbitSquash);
                    _orbs[i].Position = orbit;
                    UpdateTrail(i, orbit, delta);
                    continue;
                }

                if (!launched[i])
                {
                    launched[i] = true;
                    starts[i] = _orbs[i].Position;
                    ends[i] = targetLocal + LandingOffset(i);
                    Vector2 direction = ends[i] - starts[i];
                    // 相邻球弧线方向相反，六球扇形散开
                    normals[i] = direction.LengthSquared() > 0.01f
                        ? direction.Normalized().Orthogonal()
                        : Vector2.Zero;
                }

                float arc = _curveAmplitude * (i % 2 == 0 ? 1f : -1f);
                Vector2 position = starts[i].Lerp(ends[i], t) + normals[i] * (Mathf.Sin(t * Mathf.Pi) * arc);
                _orbs[i].Position = position;
                UpdateTrail(i, position, delta);

                if (t >= 1f && _landed[i].TrySetResult())
                {
                    StartImpact(i);
                    ExplodeAt(GlobalPosition + ends[i]);
                }
            }
        }

        CompleteRemainingLandings();
    }

    /// <summary>命中：光球就地停住，按当前拖尾长度算尾端前推速度，使其在渐隐结束时正好追上头部。</summary>
    private void StartImpact(int index)
    {
        _impactElapsed[index] = 0f;

        Line2D trail = _trails[index];
        float length = 0f;
        for (int i = 1; i < trail.GetPointCount(); i++)
        {
            length += trail.GetPointPosition(i - 1).DistanceTo(trail.GetPointPosition(i));
        }

        _trailRetractSpeed[index] = ImpactFadeSeconds > 0f ? length / ImpactFadeSeconds : length;
    }

    /// <summary>命中后：光球停住并与拖尾同步淡出，拖尾尾端逐帧前推，追上头部即消失。</summary>
    public override void _Process(double doubleDelta)
    {
        if (IsPlaybackPaused || _orbs.Count == 0)
        {
            return;
        }

        float delta = (float)doubleDelta;
        for (int i = 0; i < _orbs.Count; i++)
        {
            if (_impactElapsed[i] < 0f || _impactSettled[i])
            {
                continue;
            }

            float elapsed = Mathf.Min(_impactElapsed[i] + delta, ImpactFadeSeconds);
            _impactElapsed[i] = elapsed;
            float alpha = 1f - elapsed / ImpactFadeSeconds;

            RetractTrail(i, _trailRetractSpeed[i] * delta);

            Color orbColor = _orbs[i].Modulate;
            orbColor.A = alpha;
            _orbs[i].Modulate = orbColor;
            Color trailColor = _trails[i].Modulate;
            trailColor.A = alpha;
            _trails[i].Modulate = trailColor;

            if (elapsed >= ImpactFadeSeconds)
            {
                _impactSettled[i] = true;
                _trails[i].ClearPoints();
                _orbs[i].Visible = false;
                _trails[i].Visible = false;
            }
        }
    }

    /// <summary>尾端沿航线前推：最旧点朝下一点挪，越过就删点，直到只剩头部一点。</summary>
    private void RetractTrail(int index, float step)
    {
        Line2D trail = _trails[index];
        while (step > 0f && trail.GetPointCount() > 1)
        {
            Vector2 tail = trail.GetPointPosition(0);
            Vector2 next = trail.GetPointPosition(1);
            float segment = tail.DistanceTo(next);
            if (step < segment)
            {
                trail.SetPointPosition(0, tail.MoveToward(next, step));
                return;
            }

            step -= segment;
            trail.RemovePoint(0);
        }
    }

    /// <summary>落点散布：黄金角取横向，纵向用小幅度余弦，保证分散、可复现且不依赖随机数。</summary>
    private Vector2 LandingOffset(int index) =>
        new(Mathf.Sin(index * 2.399963f) * _spreadX,
            Mathf.Cos(index * 1.9416f) * _spreadY);

    /// <summary>单颗光球落点爆炸；同点（怪物版六球齐落）只播一次。</summary>
    private void ExplodeAt(Vector2 globalPosition)
    {
        if (!_exploded.Add(new Vector2I(Mathf.RoundToInt(globalPosition.X), Mathf.RoundToInt(globalPosition.Y))))
        {
            return;
        }

        OnOrbExploded(globalPosition);

        NCombatRoom? room = NCombatRoom.Instance;
        if (room?.CombatVfxContainer != null)
        {
            VfxCmd.PlayVfx(globalPosition, "vfx/vfx_fire_burst", room.CombatVfxContainer);
        }
    }

    protected virtual void OnOrbExploded(Vector2 globalPosition)
    {
    }

    /// <summary>放行所有等待方；没来得及命中的球直接标记完成，避免渐隐等待卡死。</summary>
    private void CompleteRemainingLandings()
    {
        for (int i = 0; i < _landed.Count; i++)
        {
            if (_impactElapsed[i] < 0f)
            {
                _impactSettled[i] = true;
            }

            _landed[i].TrySetResult();
        }
    }

    /// <summary>等各球自己的渐隐跑完再销毁节点；渐隐由 _Process 并行推进，互不等待。</summary>
    private async Task FadeAndFreeAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested && !AllImpactsSettled())
        {
            await this.AwaitProcessFrame();
        }

        if (!token.IsCancellationRequested)
        {
            this.QueueFreeSafely();
        }
    }

    private bool AllImpactsSettled()
    {
        for (int i = 0; i < _orbs.Count; i++)
        {
            if (!_impactSettled[i])
            {
                return false;
            }
        }

        return true;
    }
}
