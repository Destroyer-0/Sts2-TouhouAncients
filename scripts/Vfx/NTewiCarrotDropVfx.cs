using System.Threading;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 因幡帝「开运大纹」的金萝卜天降：萝卜从屏幕上方不可见处加速自转下落，砸到落点后隐藏萝卜、
/// 在落点播「帝的击中」序列帧并震屏。<see cref="Landed"/> 在命中瞬间完成，供伤害结算对齐。
/// 挂载在 res://images/sprite/tewi/tewi_carrot_drop.tscn 根节点。
/// </summary>
public partial class NTewiCarrotDropVfx : Node2D
{
    /// <summary>场景内部路径（相对 res:// 的完整路径，不走 SceneHelper 的 scenes/ 前缀）。</summary>
    public const string ScenePath = "res://images/sprite/tewi/tewi_carrot_drop.tscn";

    private const string HitScenePath = "res://images/sprite/tewi/tewi_carrot_hit.tscn";

    /// <summary>下落耗时，与怪物攻击动画接近：动画播完时萝卜刚好砸到。</summary>
    private const float DropSeconds = 0.55f;

    /// <summary>起落单轴偏移（像素）：起点在落点右上方 45°，两轴同值保证斜向落姿且整段在屏幕外起步。</summary>
    private const float DropOffset = 1100f;

    /// <summary>下落全程自转角度。贴图本身尖朝右下（斜 45°），转 450° 收在尖朝左下，正对落点方向。</summary>
    private const float SpinDegrees = 450f;

    /// <summary>击中序列帧播完所需时长（24 帧 @30fps），之后本节点自删。</summary>
    private const float HitLingerSeconds = 1f;

    private readonly TaskCompletionSource _landed = new();

    private Sprite2D? _carrot;

    private CancellationTokenSource? _cts;

    /// <summary>命中瞬间完成；调用方用它把伤害结算对齐到落地那一刻。</summary>
    public Task Landed => _landed.Task;

    /// <summary>
    /// 创建天降萝卜节点，落点为 <paramref name="target"/>。加入场景树后自动开始下落。
    /// </summary>
    public static NTewiCarrotDropVfx? Create(Vector2 target)
    {
        if (TestMode.IsOn)
        {
            return null;
        }

        NTewiCarrotDropVfx vfx = PreloadManager.Cache.GetScene(ScenePath)
            .Instantiate<NTewiCarrotDropVfx>(PackedScene.GenEditState.Disabled);
        vfx.GlobalPosition = target;
        return vfx;
    }

    public override void _Ready()
    {
        _carrot = GetNodeOrNull<Sprite2D>("Carrot");
        TaskHelper.RunSafely(DropAsync());
    }

    public override void _ExitTree()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        // 中途被清掉时放行等待方，否则怪物行动会一直挂起
        _landed.TrySetResult();
    }

    private async Task DropAsync()
    {
        _cts = new CancellationTokenSource();
        if (_carrot == null)
        {
            _landed.TrySetResult();
            this.QueueFreeSafely();
            return;
        }

        double elapsed = 0.0;
        while (elapsed < DropSeconds && !_cts.IsCancellationRequested)
        {
            float t = (float)(elapsed / DropSeconds);
            // 平方缓入：越落越快，符合自由落体观感；起点固定在落点右上 45° 方向
            _carrot.Position = new Vector2(DropOffset, -DropOffset) * (1f - t * t);
            _carrot.RotationDegrees = SpinDegrees * t;
            elapsed += await this.AwaitProcessFrame(_cts.Token);
        }
        if (_cts.IsCancellationRequested)
            return;

        _carrot.Visible = false;
        SpawnHitVfx();
        NGame.Instance?.ScreenShake(ShakeStrength.Weak, ShakeDuration.Short);
        _landed.TrySetResult();

        await Cmd.Wait(HitLingerSeconds, _cts.Token);
        this.QueueFreeSafely();
    }

    /// <summary>
    /// 击中帧挂到同层容器而非本节点下：本节点稍后就自删，序列帧要能活到播完。
    /// </summary>
    private void SpawnHitVfx()
    {
        if (GetParent() is not { } parent)
            return;

        Node2D hit = PreloadManager.Cache.GetScene(HitScenePath)
            .Instantiate<Node2D>(PackedScene.GenEditState.Disabled);
        parent.AddChildSafely(hit);
        hit.GlobalPosition = GlobalPosition;
    }
}
