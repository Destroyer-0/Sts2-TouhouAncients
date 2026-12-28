using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

public partial class NPhilosopherStonesVfx : Node2D
{
    public const string ScenePath = "res://scenes/vfx/servant_patchouli.tscn";

    // 金、木、水、火、土、日、月。
    private static readonly Color[] Elements =
    [
        new("ffce37"), new("42ed84"), new("269dff"), new("ff3845"),
        new("b67538"), new("ff821c"), new("adbbff")
    ];

    private readonly ColorRect[] _stones = new ColorRect[Elements.Length];
    private ColorRect _circle = null!;
    private float _elapsed;

    public static void Play(Creature owner)
    {
        if (TestMode.IsOn || NCombatRoom.Instance?.GetCreatureNode(owner) is not { } host)
            return;

        var fx = PreloadManager.Cache.GetScene(ScenePath).Instantiate<NPhilosopherStonesVfx>();
        var box = host.Hitbox;
        fx.Position = box.Position + box.Size * new Vector2(0.5f, 1f);
        fx.Scale = Vector2.One * Mathf.Clamp(box.Size.X / 220f, 0.78f, 1.25f);
        host.AddChildSafely(fx);
    }

    public override void _Ready()
    {
        _circle = GetNode<ColorRect>("Ground/Circle");
        // 整组放在玩家背后，场景内的 Ground 先于宝石绘制。
        GetParent().MoveChild(this, 0);
        var stone = GetNode<ColorRect>("Stone");
        for (int i = 0; i < _stones.Length; i++)
        {
            var gem = i == 0 ? stone : (ColorRect)stone.Duplicate();
            if (i != 0) AddChild(gem);
            gem.SelfModulate = Elements[i];
            _stones[i] = gem;
        }
        _Process(0);
    }

    public override void _Process(double delta)
    {
        _elapsed += (float)delta;
        if (_elapsed >= 1.05f)
        {
            QueueFree();
            return;
        }

        float fade = 1f - Mathf.SmoothStep(0.80f, 1.05f, _elapsed);
        float cast = Mathf.Clamp((_elapsed - 0.43f) / 0.62f, 0f, 1f);
        _circle.Visible = cast > 0;
        _circle.Rotation = Mathf.Pi * 0.5f + cast * 2.6f;
        _circle.Scale = Vector2.One * (0.15f + 0.95f * Mathf.Sqrt(cast));
        _circle.Modulate = Colors.White with { A = Mathf.SmoothStep(0f, 0.16f, cast) * fade };

        for (int i = 0; i < _stones.Length; i++)
        {
            var gem = _stones[i];
            float t = _elapsed - i * 0.055f;
            gem.Visible = t >= 0;
            if (!gem.Visible) continue;

            float appear = Mathf.SmoothStep(0f, 0.11f, t);
            float angle = _circle.Rotation + i * Mathf.Tau / _stones.Length;
            Vector2 orbit = Vector2.FromAngle(angle) * new Vector2(174, 61);
            gem.Position = orbit - gem.PivotOffset + Vector2.Up * (appear * 13f + 4f * Mathf.Sin(t * 9f));
            gem.Scale = Vector2.One * appear * (1f + 0.22f * Mathf.Sin(appear * Mathf.Pi)) * fade;
            gem.Modulate = Colors.White with { A = fade };
        }
    }
}
