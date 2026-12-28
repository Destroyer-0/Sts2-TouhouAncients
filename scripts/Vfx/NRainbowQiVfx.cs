using System;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.TestSupport;
using TouhouAncients.Scripts.powers;

namespace TouhouAncients.Scripts.Vfx;

public partial class NRainbowQiVfx : Node2D
{
    public const string ScenePath = "res://scenes/vfx/servant_hongmeiling.tscn";
    private const string NodeName = "RainbowQi";
    private const float FadeDuration = 0.35f;

    private Func<bool>? _isActive;
    private Node2D _back = null!;
    private ShaderMaterial _frontMist = null!;
    private ShaderMaterial _backMist = null!;
    private ColorRect _star = null!;
    private float _elapsed;
    private float _burst;
    private float _fade;
    private bool _dismissing;

    public static void Play(Creature owner)
    {
        if (TestMode.IsOn || owner.GetPower<VigorOnBlockPower>() == null ||
            NCombatRoom.Instance?.GetCreatureNode(owner) is not { } host)
            return;

        if (host.GetNodeOrNull<NRainbowQiVfx>(NodeName) is { } active && !active.IsQueuedForDeletion())
        {
            active.Recast();
            return;
        }

        var fx = PreloadManager.Cache.GetScene(ScenePath).Instantiate<NRainbowQiVfx>();
        fx.Name = NodeName;
        // 离线预览不加载 BaseLib，Power 类型引用只留在实战入口。
        fx._isActive = () => !owner.IsDead && !CombatManager.Instance.IsOverOrEnding
            && owner.GetPower<VigorOnBlockPower>() != null;
        var box = host.Hitbox;
        fx.Position = box.Position + box.Size * 0.5f;
        fx.Scale = Vector2.One * Mathf.Clamp(Mathf.Max(box.Size.X / 220f, box.Size.Y / 280f), 0.75f, 1.35f);
        host.AddChildSafely(fx);
    }

    public override void _Ready()
    {
        _star = GetNode<ColorRect>("Star");
        _frontMist = (ShaderMaterial)GetNode<ColorRect>("Front").Material;
        _backMist = (ShaderMaterial)GetNode<ColorRect>("Back/Mist").Material;
        _back = GetNode<Node2D>("Back");
        // 让后半圈经过角色背后，保留战斗层原有的 ZIndex。
        var host = GetParent();
        _back.Reparent(host, false);
        _back.Transform = Transform;
        host.MoveChild(_back, 0);
        _Process(0);
    }

    internal void Recast()
    {
        _burst = 0f;
        _dismissing = false;
    }

    internal void Dismiss() => _dismissing = true;

    public override void _Process(double delta)
    {
        // 死亡清场可能跳过 Power 的 AfterRemoved。
        if (!_dismissing && _isActive?.Invoke() == false)
            Dismiss();

        // 背面已挂到玩家节点，需与正面同步淡出。重施时从当前透明度恢复。
        if (_dismissing || _fade > 0f)
        {
            _fade = Mathf.MoveToward(_fade, _dismissing ? 1f : 0f, (float)delta / FadeDuration);
            Modulate = _back.Modulate = Colors.White with { A = 1f - Mathf.SmoothStep(0f, 1f, _fade) };
            if (_fade >= 1f)
            {
                QueueFree();
                return;
            }
        }

        _elapsed += (float)delta;
        _burst += (float)delta;
        _star.Visible = _burst < 0.72f;
        if (_star.Visible)
            ((ShaderMaterial)_star.Material).SetShaderParameter("elapsed", _burst);
        _frontMist.SetShaderParameter("elapsed", _elapsed);
        _backMist.SetShaderParameter("elapsed", _elapsed);
    }

    public override void _ExitTree()
    {
        if (GodotObject.IsInstanceValid(_back))
            _back.QueueFree();
    }
}
