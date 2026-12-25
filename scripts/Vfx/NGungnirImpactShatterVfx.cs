using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>冈格尼尔命中时在目标位置炸开的小范围屏幕玻璃碎裂、扭曲与震屏特效。</summary>
public partial class NGungnirImpactShatterVfx : Node2D
{
    public const string ScenePath = "res://scenes/vfx/gungnir_impact_shatter.tscn";

    private const float Duration = 0.58f;

    private Vector2 _spawnGlobalPos;
    private ShaderMaterial? _material;
    private bool _isPreviewMode;
    private double _elapsed;
    private bool _playing;

    /// <summary>从缓存场景实例化并绑定目标受击中心。</summary>
    public static NGungnirImpactShatterVfx? Create(Creature target)
    {
        if (TestMode.IsOn)
            return null;

        NCreature? creatureNode = NCombatRoom.Instance?.GetCreatureNode(target);
        if (creatureNode == null || !GodotObject.IsInstanceValid(creatureNode))
            return null;

        NGungnirImpactShatterVfx vfx = PreloadManager.Cache.GetScene(ScenePath)
            .Instantiate<NGungnirImpactShatterVfx>(PackedScene.GenEditState.Disabled);
        vfx._spawnGlobalPos = creatureNode.VfxSpawnPosition;
        return vfx;
    }

    /// <summary>离线预览用：直接在指定全局坐标创建碎裂特效，不依赖 STS2 单例。</summary>
    public static NGungnirImpactShatterVfx? CreateAt(Vector2 globalPos)
    {
        if (!ResourceLoader.Exists(ScenePath)
            || ResourceLoader.Load<PackedScene>(ScenePath) is not { } scene)
            return null;

        NGungnirImpactShatterVfx vfx = scene.Instantiate<NGungnirImpactShatterVfx>(PackedScene.GenEditState.Disabled);
        vfx._spawnGlobalPos = globalPos;
        vfx._isPreviewMode = true;
        return vfx;
    }

    public override void _Ready()
    {
        GlobalPosition = _spawnGlobalPos;
        ZIndex = 0;

        ColorRect? rect = GetNodeOrNull<ColorRect>("BackBufferCopy/ShatterRect");
        _material = rect?.Material as ShaderMaterial;
        _material?.SetShaderParameter("seed_offset", (float)GD.RandRange(0.0, 100.0));
        _material?.SetShaderParameter("progress", 0f);

        _elapsed = 0.0;
        _playing = true;

        if (!_isPreviewMode)
        {
            NGame.Instance?.ScreenShake(ShakeStrength.Strong, ShakeDuration.Short);
            NCombatRoom.Instance?.RadialBlur(VfxPosition.Right);
        }
    }

    public override void _Process(double delta)
    {
        if (!_playing)
            return;

        _elapsed += delta;
        float t = Mathf.Clamp((float)(_elapsed / Duration), 0f, 1f);
        _material?.SetShaderParameter("progress", t);

        if (_elapsed >= Duration)
        {
            _playing = false;
            if (_isPreviewMode)
            {
                QueueFree();
            }
            else
            {
                this.QueueFreeSafely();
            }
        }
    }
}
