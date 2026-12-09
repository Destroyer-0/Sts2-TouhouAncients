using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 因幡帝「狡兔三窟」的四叶草印记：在目标身上快速渐显，随后 1 秒内放大并渐隐。
/// <see cref="Finished"/> 在完全隐去后完成，调用方据此延后结算格挡与胆小。
/// 挂载在 res://images/sprite/tewi/tewi_lucky_clover.tscn 根节点。
/// </summary>
public partial class NTewiLuckyCloverVfx : Sprite2D
{
    /// <summary>场景内部路径（相对 res:// 的完整路径，不走 SceneHelper 的 scenes/ 前缀）。</summary>
    public const string ScenePath = "res://images/sprite/tewi/tewi_lucky_clover.tscn";

    private const float FadeInSeconds = 0.12f;
    private const float GrowSeconds = 0.5f;

    /// <summary>出现时的起始缩放。</summary>
    private const float StartScale = 0.55f;

    /// <summary>渐显完成时的缩放，留一点弹起感。</summary>
    private const float PopScale = 0.8f;

    /// <summary>渐隐结束时的缩放。</summary>
    private const float EndScale = 3f;

    private readonly TaskCompletionSource _finished = new();

    /// <summary>完全隐去后完成。</summary>
    public Task Finished => _finished.Task;

    /// <summary>
    /// 创建四叶草印记节点。加入场景树后自动播放。
    /// </summary>
    public static NTewiLuckyCloverVfx? Create(Vector2 position)
    {
        if (TestMode.IsOn)
        {
            return null;
        }

        NTewiLuckyCloverVfx vfx = PreloadManager.Cache.GetScene(ScenePath)
            .Instantiate<NTewiLuckyCloverVfx>(PackedScene.GenEditState.Disabled);
        vfx.GlobalPosition = position;
        return vfx;
    }

    public override void _Ready()
    {
        Modulate = new Color(1f, 1f, 1f, 0f);
        Scale = Vector2.One * StartScale;
        TaskHelper.RunSafely(PlayAsync());
    }

    public override void _ExitTree() => _finished.TrySetResult();

    private async Task PlayAsync()
    {
        Tween fadeIn = CreateTween();
        fadeIn.SetParallel(true);
        fadeIn.TweenProperty(this, "modulate:a", 1f, FadeInSeconds);
        fadeIn.TweenProperty(this, "scale", Vector2.One * PopScale, FadeInSeconds)
            .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        await Cmd.Wait(FadeInSeconds);

        if (!IsInsideTree())
            return;

        Tween fadeOut = CreateTween();
        fadeOut.SetParallel(true);
        fadeOut.TweenProperty(this, "modulate:a", 0f, GrowSeconds)
            .SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        fadeOut.TweenProperty(this, "scale", Vector2.One * EndScale, GrowSeconds)
            .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        await Cmd.Wait(GrowSeconds);

        _finished.TrySetResult();
        if (IsInsideTree())
            this.QueueFreeSafely();
    }
}
