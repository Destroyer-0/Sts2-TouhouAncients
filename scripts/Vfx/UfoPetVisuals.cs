using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;
using TouhouAncients.Scripts.relics;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 幻灭三叉戟 UFO 宠物的视觉与环绕旋转控制脚本。
/// </summary>
public partial class UfoPetVisuals : NCreatureVisuals
{
    private const float OrbitSpeed = 2.0f;
    private const float MinRadiusX = 115f;
    private const float RadiusY = 34f;
    private const float BobAmplitude = 8f;
    private const float DepthScaleAmount = 0.16f;
    private const float TiltAmount = 0.12f;

    private AnimatedSprite2D? _sprite;
    private Vector2 _baseSpriteScale = new(0.33f, 0.33f);
    private string _skin = DisillusionTrident.SkinOptions[0];
    private bool _skinConfigured;
    private float _angle;

    public void SetSkin(string skin)
    {
        _skin = skin;
        _skinConfigured = true;
        PlayCurrentSkin();
    }

    public override void _Ready()
    {
        base._Ready();

        _sprite = Body as AnimatedSprite2D;
        if (_sprite != null)
        {
            _baseSpriteScale = _sprite.Scale;
        }

        if (!_skinConfigured
            && GetParent() is NCreature petNode
            && petNode.Entity.PetOwner?.GetRelic<DisillusionTrident>() is { } relic
            && !string.IsNullOrEmpty(relic.Skin))
        {
            _skin = relic.Skin;
        }

        PlayCurrentSkin();
        UpdateOrbit();
    }

    public override void _Process(double delta)
    {
        _angle = (_angle + OrbitSpeed * (float)delta) % Mathf.Tau;
        UpdateOrbit();
    }

    private void PlayCurrentSkin()
    {
        if (_sprite == null || !GodotObject.IsInstanceValid(_sprite))
        {
            return;
        }

        string animName = _skin switch
        {
            "blue" => "idle_blue",
            "green" => "idle_green",
            _ => "idle_red",
        };
        _sprite.Play(animName);
    }

    private void UpdateOrbit()
    {
        if (GetParent() is not NCreature petNode || !GodotObject.IsInstanceValid(petNode))
        {
            return;
        }

        NCreature? ownerNode = petNode.Entity.PetOwner?.Creature.GetCreatureNode();
        if (ownerNode == null || !GodotObject.IsInstanceValid(ownerNode))
        {
            return;
        }

        Vector2 ownerScale = ownerNode.Visuals.Scale;
        Vector2 localCenter = ownerNode.Visuals.VfxSpawnPosition.Position;
        if (localCenter == Vector2.Zero)
        {
            localCenter = ownerNode.Visuals.Bounds.Position + ownerNode.Visuals.Bounds.Size * 0.5f;
        }

        Vector2 orbitCenter = ownerNode.Position + localCenter * ownerScale;
        float radiusX = Mathf.Max(MinRadiusX, ownerNode.Visuals.Bounds.Size.X * 0.55f * Mathf.Abs(ownerScale.X));
        float radiusY = RadiusY * Mathf.Abs(ownerScale.Y);

        float cos = Mathf.Cos(_angle);
        float sin = Mathf.Sin(_angle);
        float bob = Mathf.Sin(_angle * 2f) * BobAmplitude;

        petNode.Position = orbitCenter + new Vector2(cos * radiusX, sin * radiusY + bob);

        if (_sprite != null && GodotObject.IsInstanceValid(_sprite))
        {
            _sprite.Scale = _baseSpriteScale * (1f + sin * DepthScaleAmount);
            _sprite.Rotation = -sin * TiltAmount;
        }

        // 用同容器内子节点次序而非 ZIndex 实现前后遮挡，避免受背景/VFX 层级影响
        UpdateSiblingOrder(petNode, ownerNode, shouldBeInFront: sin >= 0f);
    }

    private static void UpdateSiblingOrder(NCreature petNode, NCreature ownerNode, bool shouldBeInFront)
    {
        Node? parent = petNode.GetParent();
        if (parent == null || parent != ownerNode.GetParent())
        {
            return;
        }

        int petIndex = petNode.GetIndex();
        int ownerIndex = ownerNode.GetIndex();
        if ((petIndex > ownerIndex) != shouldBeInFront)
        {
            parent.MoveChild(petNode, ownerIndex);
        }
    }
}
