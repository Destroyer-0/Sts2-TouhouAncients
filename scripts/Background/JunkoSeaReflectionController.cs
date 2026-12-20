using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace TouhouAncients.Scripts.Background;

/// <summary>纯狐海面战斗立绘倒影与静海状态控制器：管理离屏倒影捕获、二阶段过渡及随绀珠悯悼层数变化的静海狂化。</summary>
public partial class JunkoSeaReflectionController : Node
{
    private const string ControllerNodeName = "SeaReflectionController";
    // 独占第 20 层 CanvasItem 可见位，避开常规渲染掩码
    private const uint ReflectionLayerMask = 1u << 19;
    private const double RetagInterval = 0.25;

    private static readonly StringName ParamReflectionTex = new("reflection_tex");
    private static readonly StringName ParamHasReflection = new("has_reflection");
    private static readonly StringName ParamLeftAxisY = new("left_axis_y");
    private static readonly StringName ParamRightAxisY = new("right_axis_y");
    private static readonly StringName ParamSplitX = new("split_x");
    private static readonly StringName ParamHorizonY = new("horizon_y");
    private static readonly StringName ParamPhaseTwoMix = new("phase_two_mix");
    private static readonly StringName ParamSeaMadness = new("sea_madness");
    private static readonly StringName ParamSeaWavePhase = new("sea_wave_phase");
    private static readonly StringName ParamUseExternalSeaPhase = new("use_external_sea_phase");

    [Export] public bool Enabled { get; set; } = true;
    [Export] public bool ReflectPlayers { get; set; } = true;
    [Export] public bool ReflectEnemies { get; set; } = true;

    [Export(PropertyHint.Range, "0.25,1.0,0.05")]
    public float ResolutionScale { get; set; } = 0.5f;

    [Export] public NodePath ReflectionOverlayPath { get; set; } = "../SeaReflection";

    [ExportGroup("Phase Two")]
    [Export] public NodePath VisualPath { get; set; } = "../Visual";
    [Export] public NodePath CosmicDustPath { get; set; } = "../CosmicDust";
    [Export] public Color PhaseTwoDustModulate { get; set; } = new(1.0f, 0.42f, 0.72f, 1.0f);
    [Export(PropertyHint.Range, "0.1,5.0,0.1")]
    public float PhaseTwoTransitionSeconds { get; set; } = 1.8f;

    [ExportGroup("Sea Madness")]
    [Export(PropertyHint.Range, "1.0,6.0,0.1")]
    public float MaxSeaRippleSpeedScale { get; set; } = 3.0f;
    [Export(PropertyHint.Range, "0.5,8.0,0.1")]
    public float SeaMadnessLerpSpeed { get; set; } = 2.6f;

    private readonly HashSet<CanvasItem> _taggedItems = new();
    private readonly HashSet<CanvasItem> _currentFrameItems = new();

    private Control? _overlay;
    private ShaderMaterial? _material;
    private ShaderMaterial? _visualMaterial;
    private CanvasItem? _cosmicDust;
    private Color _baseDustModulate = Colors.White;
    private SubViewport? _subViewport;
    private Tween? _phaseTwoTween;
    private float _phaseTwoMix;
    private int _protectionSlots;
    private float _targetSeaMadness;
    private float _seaMadness;
    private float _seaWavePhase;
    private double _retagTimer;

    private Node? _previewLeftVisual;
    private Node2D? _previewLeftFoot;
    private Node? _previewRightVisual;
    private Node2D? _previewRightFoot;

    public float CurrentPhaseTwoMix => _phaseTwoMix;
    public float CurrentSeaMadness => _seaMadness;

    /// <summary>仿照 JunkoLifeMarkerDisplay：本机玩家获得绀珠悯悼时记录初始层数，非静海地图直接跳过。</summary>
    public static void AttachProtection(Creature creature, int amount)
    {
        if (amount <= 0 || !LocalContext.IsMe(creature)) return;
        FindActive()?.SetProtectionSlots(amount);
    }

    /// <summary>本机玩家绀珠悯悼层数变动时更新静海狂化目标，非静海地图直接跳过。</summary>
    public static void SyncProtection(Creature creature, int remaining)
    {
        if (!LocalContext.IsMe(creature)) return;
        FindActive()?.SetProtectionRemaining(remaining);
    }

    /// <summary>本机玩家绀珠悯悼被移除时恢复静海状态，非静海地图直接跳过。</summary>
    public static void DetachProtection(Creature creature)
    {
        if (!LocalContext.IsMe(creature)) return;
        FindActive()?.ResetProtection();
    }

    /// <summary>触发当前静海背景平滑进入二阶段，非静海地图直接跳过。</summary>
    public static void EnterPhaseTwo(float targetMix = 1f, float duration = -1f) =>
        FindActive()?.TransitionToPhaseTwo(targetMix, duration);

    private static JunkoSeaReflectionController? FindActive() =>
        NCombatRoom.Instance?.Background?.GetNodeOrNull<JunkoSeaReflectionController>(ControllerNodeName);

    public override void _Ready()
    {
        _overlay = ResolveOverlay();
        _material = _overlay?.Material as ShaderMaterial;
        _visualMaterial = ResolveCanvasItem(VisualPath, "Visual")?.Material as ShaderMaterial;
        _cosmicDust = ResolveCanvasItem(CosmicDustPath, "CosmicDust");
        if (_cosmicDust != null)
        {
            _baseDustModulate = _cosmicDust.Modulate;
        }
        PushSeaMadnessUniforms();
        SetReflectionActive(false);
    }

    public override void _ExitTree()
    {
        _phaseTwoTween?.Kill();
        _phaseTwoTween = null;
        RestoreAllTaggedLayers();
        SetReflectionActive(false);
        if (IsInstanceValid(_subViewport))
        {
            _subViewport!.QueueFree();
        }
        _subViewport = null;
    }

    /// <summary>平滑切换背景基调、星尘粒子与海面倒影至二阶段狂气血红状态。</summary>
    public void TransitionToPhaseTwo(float targetMix = 1f, float duration = -1f)
    {
        float clamped = Mathf.Clamp(targetMix, 0f, 1f);
        float seconds = duration >= 0f ? duration : PhaseTwoTransitionSeconds;

        _phaseTwoTween?.Kill();
        _phaseTwoTween = null;

        if (seconds <= 0.01f)
        {
            ApplyPhaseTwoMix(clamped);
            return;
        }

        _phaseTwoTween = CreateTween();
        _phaseTwoTween.SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        _phaseTwoTween.TweenMethod(Callable.From<float>(ApplyPhaseTwoMix), _phaseTwoMix, clamped, seconds);
    }

    private void ApplyPhaseTwoMix(float mix)
    {
        _phaseTwoMix = Mathf.Clamp(mix, 0f, 1f);
        _visualMaterial?.SetShaderParameter(ParamPhaseTwoMix, _phaseTwoMix);
        _material?.SetShaderParameter(ParamPhaseTwoMix, _phaseTwoMix);
        if (IsInstanceValid(_cosmicDust))
        {
            _cosmicDust!.Modulate = _baseDustModulate.Lerp(PhaseTwoDustModulate, _phaseTwoMix);
        }
    }

    /// <summary>立即设定二阶段过渡系数（供预览滑条实时拖动）。</summary>
    public void SetPhaseTwoMixImmediate(float mix)
    {
        _phaseTwoTween?.Kill();
        _phaseTwoTween = null;
        ApplyPhaseTwoMix(mix);
    }

    /// <summary>注册独立预览场景的占位角色（仅在无 NCombatRoom 时生效）。</summary>
    public void SetPreviewTargets(Node? leftVisual, Node2D? leftFoot, Node? rightVisual, Node2D? rightFoot)
    {
        _previewLeftVisual = leftVisual;
        _previewLeftFoot = leftFoot;
        _previewRightVisual = rightVisual;
        _previewRightFoot = rightFoot;
        _retagTimer = 0.0;
    }

    /// <summary>设定初始绀珠悯悼槽位数并将当前层数置满。</summary>
    public void SetProtectionSlots(int slots)
    {
        if (slots <= 0) return;
        _protectionSlots = Mathf.Max(_protectionSlots, slots);
        SetProtectionRemaining(slots);
    }

    /// <summary>按剩余绀珠悯悼层数更新静海紫红与扰动加速目标（0 层拉满，满层为 0）。</summary>
    public void SetProtectionRemaining(int remaining)
    {
        int clamped = Mathf.Max(0, remaining);
        if (_protectionSlots <= 0)
        {
            if (clamped <= 0) return;
            _protectionSlots = clamped;
        }
        else if (clamped > _protectionSlots)
        {
            _protectionSlots = clamped;
        }

        _targetSeaMadness = Mathf.Clamp(1f - (float)clamped / _protectionSlots, 0f, 1f);
    }

    /// <summary>重置静海狂化状态。</summary>
    public void ResetProtection()
    {
        _protectionSlots = 0;
        _targetSeaMadness = 0f;
    }

    /// <summary>立即设定静海狂化值（供预览重置）。</summary>
    public void SetSeaMadnessImmediate(float madness)
    {
        _targetSeaMadness = Mathf.Clamp(madness, 0f, 1f);
        _seaMadness = _targetSeaMadness;
        PushSeaMadnessUniforms();
    }

    private void TickSeaMadness(double delta)
    {
        float dt = (float)delta;
        if (!Mathf.IsEqualApprox(_seaMadness, _targetSeaMadness))
        {
            float weight = 1f - Mathf.Exp(-Mathf.Max(0.1f, SeaMadnessLerpSpeed) * dt);
            _seaMadness = Mathf.Lerp(_seaMadness, _targetSeaMadness, weight);
            if (Mathf.Abs(_seaMadness - _targetSeaMadness) < 0.001f)
            {
                _seaMadness = _targetSeaMadness;
            }
        }

        // 按 delta 连续积分水波相位，随层数下降加速时不会出现相位跳变
        float speedScale = Mathf.Lerp(1f, Mathf.Max(1f, MaxSeaRippleSpeedScale), _seaMadness);
        _seaWavePhase += dt * speedScale;
        PushSeaMadnessUniforms();
    }

    private void PushSeaMadnessUniforms()
    {
        if (_visualMaterial != null)
        {
            _visualMaterial.SetShaderParameter(ParamSeaMadness, _seaMadness);
            _visualMaterial.SetShaderParameter(ParamSeaWavePhase, _seaWavePhase);
            _visualMaterial.SetShaderParameter(ParamUseExternalSeaPhase, 1.0f);
        }

        if (_material != null)
        {
            _material.SetShaderParameter(ParamSeaMadness, _seaMadness);
            _material.SetShaderParameter(ParamSeaWavePhase, _seaWavePhase);
            _material.SetShaderParameter(ParamUseExternalSeaPhase, 1.0f);
        }
    }

    public override void _Process(double delta)
    {
        TickSeaMadness(delta);

        if (!Enabled || _material == null || _overlay == null)
        {
            DisableReflection();
            return;
        }

        NCombatRoom? room = NCombatRoom.Instance;
        bool inCombat = room != null && IsInstanceValid(room);
        bool inPreview = !inCombat && (IsInstanceValid(_previewLeftVisual) || IsInstanceValid(_previewRightVisual));
        if (!inCombat && !inPreview)
        {
            DisableReflection();
            return;
        }

        Viewport? mainViewport = GetViewport();
        if (mainViewport == null)
        {
            return;
        }

        Rect2 visibleRect = mainViewport.GetVisibleRect();
        Vector2 visibleSize = visibleRect.Size;
        if (visibleSize.X < 2f || visibleSize.Y < 2f)
        {
            return;
        }

        EnsureSubViewport(mainViewport, visibleSize);
        if (_subViewport == null)
        {
            return;
        }

        _subViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Always;
        Transform2D toVisible = Transform2D.Identity.Translated(-visibleRect.Position) * mainViewport.CanvasTransform;
        SyncSubViewportTransform(toVisible, visibleSize);

        // 定期复扫，捕获中途召唤的宠物、FormVfx 或立绘节点变更
        _retagTimer -= delta;
        if (_retagTimer <= 0.0 || _taggedItems.Count == 0)
        {
            _retagTimer = RetagInterval;
            if (inCombat)
            {
                SyncCreatureVisibilityLayers(room!);
            }
            else
            {
                SyncPreviewVisibilityLayers();
            }
        }

        if (inCombat)
        {
            UpdateReflectionAxes(room!, toVisible, visibleSize);
        }
        else
        {
            UpdatePreviewAxes(toVisible, visibleSize);
        }
        SetReflectionActive(true);
    }

    private void EnsureSubViewport(Viewport mainViewport, Vector2 visibleSize)
    {
        if (!IsInstanceValid(_subViewport))
        {
            _subViewport = new SubViewport
            {
                Name = "JunkoReflectionViewport",
                TransparentBg = true,
                HandleInputLocally = false,
                GuiDisableInput = true,
                AudioListenerEnable2D = false,
                AudioListenerEnable3D = false,
                CanvasCullMask = ReflectionLayerMask,
                RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
                RenderTargetClearMode = SubViewport.ClearMode.Always,
            };
            AddChild(_subViewport);
            _material?.SetShaderParameter(ParamReflectionTex, _subViewport.GetTexture());
        }

        if (_subViewport!.World2D != mainViewport.World2D)
        {
            _subViewport.World2D = mainViewport.World2D;
        }

        float scale = Mathf.Clamp(ResolutionScale, 0.25f, 1.0f);
        Vector2I targetSize = new(
            Mathf.Max(64, Mathf.RoundToInt(visibleSize.X * scale)),
            Mathf.Max(64, Mathf.RoundToInt(visibleSize.Y * scale)));

        if (_subViewport.Size != targetSize)
        {
            _subViewport.Size = targetSize;
        }
    }

    private void SyncSubViewportTransform(Transform2D toVisible, Vector2 visibleSize)
    {
        if (_subViewport == null)
        {
            return;
        }

        Vector2 scaleRatio = new(
            _subViewport.Size.X / visibleSize.X,
            _subViewport.Size.Y / visibleSize.Y);
        _subViewport.CanvasTransform = Transform2D.Identity.Scaled(scaleRatio) * toVisible;
    }

    private void SyncCreatureVisibilityLayers(NCombatRoom room)
    {
        _currentFrameItems.Clear();

        foreach (NCreature creature in room.CreatureNodes)
        {
            if (!IsInstanceValid(creature) || !IsInstanceValid(creature.Visuals))
            {
                continue;
            }

            bool isAlly = creature.Entity.Side == CombatSide.Player;
            if (isAlly && !ReflectPlayers) continue;
            if (!isAlly && !ReflectEnemies) continue;

            // Godot 4 CanvasCullMask 按父子层级裁剪，必须同时放行直系容器祖先链
            TagAncestors(creature.Visuals);
            TagVisualSubtree(creature.Visuals, creature.Visuals.Bounds);
        }

        PruneUntaggedLayers();
    }

    private void SyncPreviewVisibilityLayers()
    {
        _currentFrameItems.Clear();

        if (ReflectPlayers && IsInstanceValid(_previewLeftVisual))
        {
            TagAncestors(_previewLeftVisual!);
            TagVisualSubtree(_previewLeftVisual!, null);
        }

        if (ReflectEnemies && IsInstanceValid(_previewRightVisual))
        {
            TagAncestors(_previewRightVisual!);
            TagVisualSubtree(_previewRightVisual!, null);
        }

        PruneUntaggedLayers();
    }

    private void PruneUntaggedLayers()
    {
        // 移除已离开战斗或被取消勾选的节点标记
        _taggedItems.RemoveWhere(item =>
        {
            if (!IsInstanceValid(item))
            {
                return true;
            }

            if (_currentFrameItems.Contains(item))
            {
                return false;
            }

            item.VisibilityLayer &= ~ReflectionLayerMask;
            return true;
        });
    }

    private void TagAncestors(Node node)
    {
        for (Node? p = node.GetParent(); p != null && p is not Viewport; p = p.GetParent())
        {
            if (p is CanvasItem ci)
            {
                MarkCanvasItem(ci);
            }
        }
    }

    private void MarkCanvasItem(CanvasItem ci)
    {
        if ((ci.VisibilityLayer & ReflectionLayerMask) == 0)
        {
            ci.VisibilityLayer |= ReflectionLayerMask;
        }
        _taggedItems.Add(ci);
        _currentFrameItems.Add(ci);
    }

    private void TagVisualSubtree(Node root, Control? boundsToSkip)
    {
        if (root == boundsToSkip || root is Label or RichTextLabel)
        {
            return;
        }

        if (root is CanvasItem ci)
        {
            MarkCanvasItem(ci);
        }

        foreach (Node child in root.GetChildren(includeInternal: true))
        {
            TagVisualSubtree(child, boundsToSkip);
        }
    }

    private void UpdateReflectionAxes(NCombatRoom room, Transform2D toVisible, Vector2 visibleSize)
    {
        if (_material == null)
        {
            return;
        }

        float fallbackY = ComputeHorizonScreenUvY(toVisible, visibleSize);
        float playerFootSum = 0f;
        int playerCount = 0;
        float allyFallbackY = fallbackY;
        bool hasAllyFallback = false;
        float allyMaxX = 0f;

        float enemyFootSum = 0f;
        int enemyCount = 0;
        float enemyMinX = 1f;

        foreach (NCreature creature in room.CreatureNodes)
        {
            if (!IsInstanceValid(creature) || !creature.Visible || creature.Modulate.A <= 0.01f)
            {
                continue;
            }

            Rect2 hitbox = creature.Hitbox.GetGlobalRect();
            if (hitbox.Size.Y <= 1f)
            {
                continue;
            }

            Vector2 footScreen = toVisible * new Vector2(hitbox.GetCenter().X, hitbox.End.Y);
            float fx = footScreen.X / visibleSize.X;
            float fy = footScreen.Y / visibleSize.Y;

            if (creature.Entity.Side == CombatSide.Player)
            {
                if (!ReflectPlayers) continue;
                allyMaxX = Mathf.Max(allyMaxX, fx);
                if (creature.Entity.IsPlayer)
                {
                    playerFootSum += fy;
                    playerCount++;
                }
                else if (!hasAllyFallback)
                {
                    allyFallbackY = fy;
                    hasAllyFallback = true;
                }
            }
            else
            {
                if (!ReflectEnemies) continue;
                enemyMinX = Mathf.Min(enemyMinX, fx);
                enemyFootSum += fy;
                enemyCount++;
            }
        }

        float leftAxisY = playerCount > 0 ? playerFootSum / playerCount : (hasAllyFallback ? allyFallbackY : fallbackY);
        float rightAxisY = enemyCount > 0 ? enemyFootSum / enemyCount : fallbackY;
        float splitX = (playerCount > 0 || hasAllyFallback) && enemyCount > 0
            ? Mathf.Clamp((allyMaxX + enemyMinX) * 0.5f, 0.25f, 0.75f)
            : 0.50f;

        _material.SetShaderParameter(ParamLeftAxisY, leftAxisY);
        _material.SetShaderParameter(ParamRightAxisY, rightAxisY);
        _material.SetShaderParameter(ParamSplitX, splitX);
    }

    private void UpdatePreviewAxes(Transform2D toVisible, Vector2 visibleSize)
    {
        if (_material == null)
        {
            return;
        }

        float fallbackY = ComputeHorizonScreenUvY(toVisible, visibleSize);
        float leftAxisY = fallbackY;
        float rightAxisY = fallbackY;
        float leftX = 0.25f;
        float rightX = 0.75f;
        bool hasLeft = false;
        bool hasRight = false;

        if (ReflectPlayers && IsInstanceValid(_previewLeftFoot))
        {
            Vector2 s = toVisible * _previewLeftFoot!.GlobalPosition;
            leftX = s.X / visibleSize.X;
            leftAxisY = s.Y / visibleSize.Y;
            hasLeft = true;
        }

        if (ReflectEnemies && IsInstanceValid(_previewRightFoot))
        {
            Vector2 s = toVisible * _previewRightFoot!.GlobalPosition;
            rightX = s.X / visibleSize.X;
            rightAxisY = s.Y / visibleSize.Y;
            hasRight = true;
        }

        float splitX = hasLeft && hasRight ? Mathf.Clamp((leftX + rightX) * 0.5f, 0.25f, 0.75f) : 0.50f;
        _material.SetShaderParameter(ParamLeftAxisY, leftAxisY);
        _material.SetShaderParameter(ParamRightAxisY, rightAxisY);
        _material.SetShaderParameter(ParamSplitX, splitX);
    }

    private float ComputeHorizonScreenUvY(Transform2D toVisible, Vector2 visibleSize)
    {
        if (_overlay == null || _material == null)
        {
            return 0.692f;
        }

        Variant horizonVar = _material.GetShaderParameter(ParamHorizonY);
        float horizonUv = horizonVar.VariantType == Variant.Type.Float ? (float)horizonVar : 0.692f;
        Rect2 rect = _overlay.GetGlobalRect();
        Vector2 horizonScreen = toVisible * new Vector2(rect.GetCenter().X, rect.Position.Y + rect.Size.Y * horizonUv);
        return Mathf.Clamp(horizonScreen.Y / visibleSize.Y, 0.1f, 0.95f);
    }

    private void DisableReflection()
    {
        if (_taggedItems.Count > 0)
        {
            RestoreAllTaggedLayers();
        }
        if (IsInstanceValid(_subViewport))
        {
            _subViewport!.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
        }
        SetReflectionActive(false);
    }

    private void SetReflectionActive(bool active)
    {
        _material?.SetShaderParameter(ParamHasReflection, active ? 1.0f : 0.0f);
    }

    private void RestoreAllTaggedLayers()
    {
        foreach (CanvasItem item in _taggedItems)
        {
            if (IsInstanceValid(item))
            {
                item.VisibilityLayer &= ~ReflectionLayerMask;
            }
        }
        _taggedItems.Clear();
        _currentFrameItems.Clear();
    }

    private Control? ResolveOverlay()
    {
        Control? node = ReflectionOverlayPath != null && !ReflectionOverlayPath.IsEmpty
            ? GetNodeOrNull<Control>(ReflectionOverlayPath)
            : null;
        return node ?? GetParent()?.GetNodeOrNull<Control>("SeaReflection");
    }

    private CanvasItem? ResolveCanvasItem(NodePath? path, string fallbackName)
    {
        CanvasItem? node = path != null && !path.IsEmpty ? GetNodeOrNull<CanvasItem>(path) : null;
        return node ?? GetParent()?.GetNodeOrNull<CanvasItem>(fallbackName);
    }
}
