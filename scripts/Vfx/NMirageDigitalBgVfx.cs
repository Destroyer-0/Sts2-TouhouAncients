using System;
using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 蜃楼背景数字化滤镜控制器：挂在 <c>BackCombatVfxContainer</c> 首位，仅过滤背景层，
/// 同时为在场角色（玩家与敌人）的 <c>NCreatureVisuals</c> 叠加白色外轮廓描边。
/// </summary>
public partial class NMirageDigitalBgVfx : Control
{
    public const string ShaderPath = "res://shaders/mirage_digital_bg.gdshader";
    public const string OutlineShaderPath = "res://shaders/mirage_character_outline.gdshader";

    public const int MaxLevel = 6;

    /// <summary>0→1 脚下圆形扩散用时（秒）。</summary>
    public const float ExpandSeconds = 0.5f;

    /// <summary>层数递增平滑过渡用时（秒）。</summary>
    public const float LevelTransitionSeconds = 0.35f;

    /// <summary>回合结束扣层回落 / 归零消失用时（秒）。</summary>
    public const float FadeOutSeconds = 0.65f;

    private const string NodeName = "MirageDigitalBgVfx";

    private static readonly StringName ParamRingCenter = new("ring_center");
    private static readonly StringName ParamAspect = new("aspect");
    private static readonly StringName ParamRingRadius = new("ring_radius");
    private static readonly StringName ParamRingEdgeAlpha = new("ring_edge_alpha");
    private static readonly StringName ParamEffectStrength = new("effect_strength");
    private static readonly StringName ParamTintStrength = new("tint_strength");
    private static readonly StringName ParamPatternDensity = new("pattern_density");
    private static readonly StringName ParamGlossBoost = new("gloss_boost");
    private static readonly StringName ParamMirageDistort = new("mirage_distort");
    private static readonly StringName ParamFadeAlpha = new("fade_alpha");

    private static readonly StringName ParamOutlineAlpha = new("outline_alpha");
    private static readonly StringName ParamOutlinePx = new("outline_px");

    /// <summary>各层（0~6）滤镜参数：2~5 层克制渐进，5→6 层在光泽与海市蜃楼扭曲上大幅跃升。</summary>
    public readonly record struct LevelParams(
        float EffectStrength,
        float TintStrength,
        float PatternDensity,
        float GlossBoost,
        float MirageDistort,
        float FadeAlpha,
        float OutlineAlpha)
    {
        public static LevelParams Lerp(LevelParams a, LevelParams b, float t) => new(
            Mathf.Lerp(a.EffectStrength, b.EffectStrength, t),
            Mathf.Lerp(a.TintStrength, b.TintStrength, t),
            Mathf.Lerp(a.PatternDensity, b.PatternDensity, t),
            Mathf.Lerp(a.GlossBoost, b.GlossBoost, t),
            Mathf.Lerp(a.MirageDistort, b.MirageDistort, t),
            Mathf.Lerp(a.FadeAlpha, b.FadeAlpha, t),
            Mathf.Lerp(a.OutlineAlpha, b.OutlineAlpha, t));
    }

    private static readonly LevelParams[] Presets =
    [
        new(0.00f, 0.00f, 0.00f, 0.00f, 0.00f, 0.00f, 0.00f), // 0：无
        new(0.22f, 0.24f, 0.1f, 0.00f, 0.00f, 1.00f, 0.45f), // 1：约 25%
        new(0.32f, 0.33f, 0.2f, 0.02f, 0.00f, 1.00f, 0.56f), // 2
        new(0.43f, 0.42f, 0.3f, 0.05f, 0.04f, 1.00f, 0.66f), // 3
        new(0.54f, 0.52f, 0.4f, 0.08f, 0.08f, 1.00f, 0.76f), // 4
        new(0.66f, 0.62f, 0.5f, 0.14f, 0.16f, 1.00f, 0.86f), // 5
        new(1.00f, 0.90f, 0.75f, 1.00f, 0.40f, 1.00f, 1.00f), // 6：满额 + 低频方块故障与清透光泽跃升
    ];

    private static NMirageDigitalBgVfx? _active;

    private static bool Available => !TestMode.IsOn
        && SaveManager.Instance.PrefsSave.FastMode != FastModeType.Instant
        && NCombatRoom.Instance?.BackCombatVfxContainer != null;

    private ShaderMaterial? _material;
    private ColorRect? _overlayRect;

    private LevelParams _currentParams;
    private LevelParams _fromParams;
    private LevelParams _targetParams;
    private float _levelElapsed;
    private float _levelDuration;

    private bool _expanding;
    private float _expandElapsed;
    private float _expandProgress = 1f;
    private float _maxRadius = 2.2f;

    private bool _dismissWhenDone;

    public static LevelParams GetPreset(int level) => Presets[Math.Clamp(level, 0, MaxLevel)];

    /// <summary>向指定材质直接写入某一档位静态参数（供预览场景复用）。</summary>
    public static void ApplyPresetToMaterial(ShaderMaterial material, int level, float ringRadius = 2.5f, float ringEdgeAlpha = 0f)
    {
        LevelParams p = GetPreset(level);
        material.SetShaderParameter(ParamEffectStrength, p.EffectStrength);
        material.SetShaderParameter(ParamTintStrength, p.TintStrength);
        material.SetShaderParameter(ParamPatternDensity, p.PatternDensity);
        material.SetShaderParameter(ParamGlossBoost, p.GlossBoost);
        material.SetShaderParameter(ParamMirageDistort, p.MirageDistort);
        material.SetShaderParameter(ParamFadeAlpha, p.FadeAlpha);
        material.SetShaderParameter(ParamRingRadius, ringRadius);
        material.SetShaderParameter(ParamRingEdgeAlpha, ringEdgeAlpha);
    }

    /// <summary>向角色白边材质同步当前档位参数（供战斗与预览共用）。</summary>
    public static void ApplyOutlineParams(ShaderMaterial outlineMaterial, LevelParams p, float expandScale = 1f)
    {
        float alpha = Mathf.Clamp(p.OutlineAlpha * p.FadeAlpha * expandScale, 0f, 1f);
        float px = 2.0f + 0.55f * p.EffectStrength + 0.25f * p.GlossBoost;
        outlineMaterial.SetShaderParameter(ParamOutlineAlpha, alpha);
        outlineMaterial.SetShaderParameter(ParamOutlinePx, px);
    }

    /// <summary>同步战斗背景滤镜至指定层数；<paramref name="expandFromZero"/> 为真时从玩家脚下 0.5s 圆形扩散。</summary>
    public static void SyncForPlayer(Player player, int amount, bool expandFromZero = false, bool slowFade = false)
    {
        int clamped = Math.Clamp(amount, 0, MaxLevel);
        if (clamped <= 0)
        {
            FadeOutAndDismiss();
            return;
        }

        if (!Available) return;

        NCombatRoom room = NCombatRoom.Instance!;
        NMirageDigitalBgVfx? vfx = GetValidActive(room);
        bool newlyCreated = false;
        if (vfx == null)
        {
            vfx = CreateInRoom(room);
            if (vfx == null) return;
            newlyCreated = true;
        }

        if (expandFromZero || newlyCreated)
        {
            vfx.StartExpand(room, player, clamped);
        }
        else
        {
            vfx.TransitionToLevel(clamped, slowFade ? FadeOutSeconds : LevelTransitionSeconds);
        }
    }

    /// <summary>平滑淡出至透明度 0 后销毁滤镜并还原角色描边。</summary>
    public static void FadeOutAndDismiss()
    {
        if (_active == null || !GodotObject.IsInstanceValid(_active))
        {
            _active = null;
            return;
        }

        _active.BeginFadeOut();
    }

    /// <summary>战斗结束或异常中断时立即销毁并还原角色描边。</summary>
    public static void DismissImmediate()
    {
        if (_active == null) return;
        NMirageDigitalBgVfx vfx = _active;
        _active = null;
        if (GodotObject.IsInstanceValid(vfx))
        {
            NMirageCreatureFx.ClearGlobalOutline();
            vfx.QueueFreeSafely();
        }
    }

    public override void _Ready()
    {
        SyncOverlayRect();
    }

    public override void _Process(double delta)
    {
        if (_material == null || !GodotObject.IsInstanceValid(_material)) return;

        SyncOverlayRect();

        float dt = (float)delta;
        if (_expanding)
        {
            _expandElapsed += dt;
            float t = Mathf.Clamp(_expandElapsed / ExpandSeconds, 0f, 1f);
            // 快出缓停：0.5 秒极速铺满全屏
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            _expandProgress = eased;
            float radius = Mathf.Lerp(0f, _maxRadius, eased);
            float edgeAlpha = t < 0.75f ? 1f : 1f - (t - 0.75f) / 0.25f;
            _material.SetShaderParameter(ParamRingRadius, radius);
            _material.SetShaderParameter(ParamRingEdgeAlpha, Mathf.Clamp(edgeAlpha, 0f, 1f));
            UpdateOutlineUniforms();
            if (t >= 1f)
            {
                _expanding = false;
                _expandProgress = 1f;
                _material.SetShaderParameter(ParamRingEdgeAlpha, 0f);
                UpdateOutlineUniforms();
            }
        }

        if (_levelDuration > 0f)
        {
            _levelElapsed += dt;
            float t = Mathf.Clamp(_levelElapsed / _levelDuration, 0f, 1f);
            float smooth = t * t * (3f - 2f * t);
            _currentParams = LevelParams.Lerp(_fromParams, _targetParams, smooth);
            ApplyCurrentParams();

            if (t >= 1f)
            {
                _levelDuration = 0f;
                if (_dismissWhenDone)
                {
                    NMirageCreatureFx.ClearGlobalOutline();
                    if (_active == this) _active = null;
                    this.QueueFreeSafely();
                }
            }
        }
    }

    public override void _ExitTree()
    {
        NMirageCreatureFx.ClearGlobalOutline();
        if (_active == this)
        {
            _active = null;
        }
    }

    private static NMirageDigitalBgVfx? GetValidActive(NCombatRoom room)
    {
        if (_active != null
            && GodotObject.IsInstanceValid(_active)
            && _active.GetParent() == room.BackCombatVfxContainer)
        {
            return _active;
        }

        _active = null;
        return null;
    }

    private static NMirageDigitalBgVfx? CreateInRoom(NCombatRoom room)
    {
        Shader? shader = ResourceLoader.Load<Shader>(ShaderPath);
        if (shader == null)
        {
            Log.Error($"[TouhouAncients] 蜃楼滤镜缺少着色器：{ShaderPath}");
            return null;
        }

        Control container = room.BackCombatVfxContainer;
        var material = new ShaderMaterial { Shader = shader };
        var vfx = new NMirageDigitalBgVfx
        {
            Name = NodeName,
            MouseFilter = MouseFilterEnum.Ignore,
            ZIndex = 0,
            _material = material,
        };
        vfx.SetAnchorsPreset(LayoutPreset.FullRect);

        // 先放 BackBufferCopy 再放滤镜矩形，均处于 index 0 且 ZIndex=0：只捕获 BgContainer
        var capture = new BackBufferCopy
        {
            Name = "MirageBgCapture",
            CopyMode = BackBufferCopy.CopyModeEnum.Viewport,
            ZIndex = 0,
        };
        vfx.AddChild(capture);

        var rect = new ColorRect
        {
            Name = "MirageBgRect",
            Material = material,
            MouseFilter = MouseFilterEnum.Ignore,
            ZIndex = 0,
        };
        vfx.AddChild(rect);
        vfx._overlayRect = rect;

        // 置为 BackCombatVfxContainer 首位，让召唤物等背后 VFX 仍画在滤镜之上
        container.AddChild(vfx);
        container.MoveChild(vfx, 0);

        _active = vfx;
        return vfx;
    }

    private void StartExpand(NCombatRoom room, Player player, int targetLevel)
    {
        _dismissWhenDone = false;
        Vector2 screen = GetViewport()?.GetVisibleRect().Size ?? new Vector2(1920f, 1080f);
        float aspect = screen.X / Mathf.Max(1f, screen.Y);
        Vector2 center = GetPlayerFeetUv(room, player, screen);

        _currentParams = GetPreset(targetLevel);
        _fromParams = _currentParams;
        _targetParams = _currentParams;
        _levelDuration = 0f;

        _maxRadius = FarCornerDistance(center, aspect) + 0.08f;
        _expanding = true;
        _expandElapsed = 0f;
        _expandProgress = 0f;

        if (_material != null)
        {
            _material.SetShaderParameter(ParamRingCenter, center);
            _material.SetShaderParameter(ParamAspect, aspect);
            _material.SetShaderParameter(ParamRingRadius, 0f);
            _material.SetShaderParameter(ParamRingEdgeAlpha, 1f);
            ApplyCurrentParams();
        }
    }

    private void TransitionToLevel(int targetLevel, float duration)
    {
        _dismissWhenDone = false;
        _fromParams = _currentParams;
        _targetParams = GetPreset(targetLevel);
        _levelElapsed = 0f;
        _levelDuration = Mathf.Max(0.05f, duration);
    }

    private void BeginFadeOut()
    {
        _dismissWhenDone = true;
        _fromParams = _currentParams;
        _targetParams = _currentParams with { FadeAlpha = 0f };
        _levelElapsed = 0f;
        _levelDuration = FadeOutSeconds;
    }

    private void ApplyCurrentParams()
    {
        if (_material != null && GodotObject.IsInstanceValid(_material))
        {
            _material.SetShaderParameter(ParamEffectStrength, _currentParams.EffectStrength);
            _material.SetShaderParameter(ParamTintStrength, _currentParams.TintStrength);
            _material.SetShaderParameter(ParamPatternDensity, _currentParams.PatternDensity);
            _material.SetShaderParameter(ParamGlossBoost, _currentParams.GlossBoost);
            _material.SetShaderParameter(ParamMirageDistort, _currentParams.MirageDistort);
            _material.SetShaderParameter(ParamFadeAlpha, _currentParams.FadeAlpha);
        }

        UpdateOutlineUniforms();
    }

    private void UpdateOutlineUniforms()
    {
        float expandScale = _expanding ? _expandProgress : 1f;
        float alpha = Mathf.Clamp(_currentParams.OutlineAlpha * _currentParams.FadeAlpha * expandScale, 0f, 1f);
        float px = 2.0f + 0.55f * _currentParams.EffectStrength + 0.25f * _currentParams.GlossBoost;
        NMirageCreatureFx.SetGlobalOutline(alpha, px);
    }

    /// <summary>按当前画布反变换将滤镜矩形严密铺满视口，避免相机缩放或震屏露边。</summary>
    private void SyncOverlayRect()
    {
        if (_overlayRect == null || !GodotObject.IsInstanceValid(_overlayRect)) return;
        Viewport? vp = GetViewport();
        if (vp == null) return;

        Vector2 screen = vp.GetVisibleRect().Size;
        if (screen.X < 1f || screen.Y < 1f) return;

        Transform2D inv = GetGlobalTransformWithCanvas().AffineInverse();
        Vector2 tl = inv * Vector2.Zero;
        Vector2 tr = inv * new Vector2(screen.X, 0f);
        Vector2 bl = inv * new Vector2(0f, screen.Y);
        Vector2 br = inv * screen;

        float minX = Mathf.Min(Mathf.Min(tl.X, tr.X), Mathf.Min(bl.X, br.X));
        float minY = Mathf.Min(Mathf.Min(tl.Y, tr.Y), Mathf.Min(bl.Y, br.Y));
        float maxX = Mathf.Max(Mathf.Max(tl.X, tr.X), Mathf.Max(bl.X, br.X));
        float maxY = Mathf.Max(Mathf.Max(tl.Y, tr.Y), Mathf.Max(bl.Y, br.Y));

        _overlayRect.Position = new Vector2(minX - 8f, minY - 8f);
        _overlayRect.Size = new Vector2(maxX - minX + 16f, maxY - minY + 16f);
        _material?.SetShaderParameter(ParamAspect, screen.X / screen.Y);
    }

    private static Vector2 GetPlayerFeetUv(NCombatRoom room, Player player, Vector2 screen)
    {
        NCreature? node = room.GetCreatureNode(player.Creature);
        if (node == null || !GodotObject.IsInstanceValid(node))
        {
            return new Vector2(0.28f, 0.72f);
        }

        Vector2 feetCanvas;
        if (node.Hitbox != null && GodotObject.IsInstanceValid(node.Hitbox))
        {
            feetCanvas = node.Hitbox.GetGlobalTransformWithCanvas()
                * new Vector2(node.Hitbox.Size.X * 0.5f, node.Hitbox.Size.Y);
        }
        else
        {
            feetCanvas = node.GetGlobalTransformWithCanvas().Origin;
        }

        return new Vector2(
            Mathf.Clamp(feetCanvas.X / Mathf.Max(1f, screen.X), 0.02f, 0.98f),
            Mathf.Clamp(feetCanvas.Y / Mathf.Max(1f, screen.Y), 0.02f, 0.98f));
    }

    public static float FarCornerDistance(Vector2 center, float aspect)
    {
        float max = 0f;
        foreach (Vector2 corner in new[] { Vector2.Zero, Vector2.Right, Vector2.Down, Vector2.One })
        {
            Vector2 offset = corner - center;
            offset.X *= aspect;
            max = Mathf.Max(max, offset.Length());
        }

        return max;
    }
}
