using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Helpers;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 饕餮血海仪式预览：Godot 编辑器里 F6 运行 scenes/debug/YuumaBloodRitualPreview.tscn 即可循环观看。
/// 覆盖血海 / 脚底粒子 / 血柱 / 巨影 / 血雾，不含 vfx_scream（战斗内才有）；
/// 「玩家」是占位方块，用来判断前 / 后台的遮挡关系。空格 / R 重播。
/// </summary>
public partial class NYuumaBloodRitualPreview : Node2D
{
    /// <summary>血雾阶段停留秒数。</summary>
    [Export] public float HoldSeconds { get; set; } = 2.5f;

    [Export] public float LoopDelaySeconds { get; set; } = 1f;

    [Export] public bool PlayFinalAttack { get; set; } = true;

    private Marker2D? _origin;
    private Node2D? _backLayer;
    private Node2D? _frontLayer;

    public override void _Ready()
    {
        _origin = GetNodeOrNull<Marker2D>("Origin");
        _backLayer = GetNodeOrNull<Node2D>("BackLayer");
        _frontLayer = GetNodeOrNull<Node2D>("FrontLayer");
        TaskHelper.RunSafely(LoopAsync());
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventKey { Pressed: true, Echo: false } key
            && key.Keycode is Key.Space or Key.R)
        {
            GetTree().ReloadCurrentScene();
        }
    }

    private async Task LoopAsync()
    {
        while (IsInsideTree())
        {
            await PlayOnceAsync();

            if (!IsInsideTree())
                return;

            await ToSignal(GetTree().CreateTimer(LoopDelaySeconds), SceneTreeTimer.SignalName.Timeout);
        }
    }

    private async Task PlayOnceAsync()
    {
        if (_origin == null || _backLayer == null)
            return;

        NYuumaBloodRitualVfx ritual = new()
        {
            PlayFinalAttack = PlayFinalAttack,
            FrontContainerOverride = _frontLayer,
        };
        _backLayer.AddChild(ritual);
        ritual.GlobalPosition = _origin.GlobalPosition;

        await ritual.StartAsync();
        await ritual.SummonAsync();
        await ToSignal(GetTree().CreateTimer(HoldSeconds), SceneTreeTimer.SignalName.Timeout);
        await ritual.FadeOutAsync();

        if (GodotObject.IsInstanceValid(ritual))
            ritual.QueueFreeSafely();
    }
}
