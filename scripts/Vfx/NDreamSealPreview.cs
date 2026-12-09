using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Helpers;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 「梦想封印」特效预览：Godot 编辑器里 F6 运行本场景即可循环观看六色光球演出。
/// 空格/R 重播，P 暂停；真实爆炸/震屏只在战斗内可用，这里用贴图 + 粒子近似。
/// </summary>
public partial class NDreamSealPreview : Node2D
{
    private const string OrbTexturePath = "res://images/sprite/reimu/fadeBall0000.png";
    private const string HintBaseText = "梦想封印 特效预览（自动循环）\n空格 / R 重播　P 暂停";

    [Export] public float OrbitSeconds { get; set; } = 1f;
    [Export] public float SpreadX { get; set; } = 150f;
    [Export] public float SpreadY { get; set; } = 45f;
    [Export] public float CurveAmplitude { get; set; } = 120f;
    [Export] public float StaggerSeconds { get; set; } = 0.07f;
    [Export] public float LoopDelaySeconds { get; set; } = 0.9f;

    private Marker2D? _caster;
    private Marker2D? _target;
    private Texture2D? _orbTexture;
    private Label? _hint;
    private NReimuOrbBarrageVfxPreview? _current;
    private bool _paused;

    public override void _Ready()
    {
        _caster = GetNode<Marker2D>("Caster");
        _target = GetNode<Marker2D>("Target");
        _hint = GetNode<Label>("Hint");
        _hint.Text = HintBaseText;
        _orbTexture = GD.Load<Texture2D>(OrbTexturePath);
        Play();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }

        switch (key.Keycode)
        {
            case Key.Space or Key.R:
                GetTree().ReloadCurrentScene();
                break;
            case Key.P:
                _paused = !_paused;
                if (_current != null)
                {
                    _current.Paused = _paused;
                }

                if (_hint != null)
                {
                    _hint.Text = _paused ? HintBaseText + "\n[已暂停]" : HintBaseText;
                }
                break;
        }
    }

    private void Play()
    {
        if (_caster == null || _target == null)
        {
            return;
        }

        NReimuOrbBarrageVfxPreview? vfx = NReimuOrbBarrageVfxPreview.Create(
            _caster.GlobalPosition, _target.GlobalPosition,
            SpreadX, SpreadY, CurveAmplitude, StaggerSeconds, OrbitSeconds);
        if (vfx == null)
        {
            return;
        }

        vfx.OrbImpacted = PlayImpactFlash;
        vfx.Paused = _paused;
        _current = vfx;
        AddChild(vfx);
        TaskHelper.RunSafely(PlayAndLoopAsync(vfx));
    }

    private async Task PlayAndLoopAsync(NReimuOrbBarrageVfxPreview vfx)
    {
        try
        {
            await vfx.PlayAsync();
        }
        catch (System.OperationCanceledException)
        {
            return;
        }

        if (_current == vfx)
        {
            _current = null;
        }

        if (!IsInsideTree())
        {
            return;
        }

        await ToSignal(GetTree().CreateTimer(LoopDelaySeconds), SceneTreeTimer.SignalName.Timeout);
        if (IsInsideTree())
        {
            Play();
        }
    }

    /// <summary>战斗外没有 vfx_fire_burst，用光球贴图 + 粒子模拟爆炸。</summary>
    private void PlayImpactFlash(Vector2 globalPosition)
    {
        // fadeBall0000.png 的黑底不透明，必须用加法混合才能只留亮部
        var additive = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };

        if (_orbTexture != null)
        {
            var flash = new Sprite2D
            {
                Texture = _orbTexture,
                Material = additive,
                GlobalPosition = globalPosition,
                Scale = Vector2.One * 1.5f,
                Modulate = new Color(1f, 0.75f, 0.35f, 0.95f),
                ZIndex = 10,
            };
            AddChild(flash);

            Tween tween = flash.CreateTween();
            tween.SetParallel();
            tween.TweenProperty(flash, "scale", Vector2.One * 7f, 0.3f)
                .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
            tween.TweenProperty(flash, "modulate:a", 0f, 0.3f);
            tween.Chain().TweenCallback(Callable.From(flash.QueueFree));
        }

        var sparks = new CpuParticles2D
        {
            Texture = _orbTexture,
            Material = additive,
            GlobalPosition = globalPosition,
            OneShot = true,
            Explosiveness = 1f,
            Amount = 16,
            Lifetime = 0.45f,
            Direction = Vector2.Up,
            Spread = 180f,
            InitialVelocityMin = 220f,
            InitialVelocityMax = 560f,
            Gravity = Vector2.Zero,
            ScaleAmountMin = 0.35f,
            ScaleAmountMax = 1.1f,
            Color = new Color(1f, 0.72f, 0.3f),
            ZIndex = 10,
        };
        AddChild(sparks);
        sparks.Emitting = true;
        sparks.Finished += sparks.QueueFree;
    }
}
