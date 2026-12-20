using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 用真实临时 <c>CanvasGroup</c> 包裹 <c>NCreatureVisuals</c> 来驱动白色外描边与接管全息影像。
/// 解包时把视觉移回 <c>NCreature</c> 并当帧移除释放 <c>CanvasGroup</c>，避免 D3D12 残留白块。
/// </summary>
public partial class NMirageCreatureFx : Node
{
    public const string ShaderPath = "res://shaders/mirage_character_outline.gdshader";

    /// <summary>接管全息进入与恢复的默认过渡时长（秒）。</summary>
    public const float DefaultHoloTransitionSeconds = 1.0f;

    private const string NodeName = "MirageCreatureFx";
    private const string WrapperName = "MirageOutlineGroup";
    private const float GroupMargin = 28f;

    private static readonly StringName ParamOutlineAlpha = new("outline_alpha");
    private static readonly StringName ParamOutlinePx = new("outline_px");
    private static readonly StringName ParamHoloMix = new("holo_mix");
    private static readonly StringName ParamEffectScale = new("effect_scale");

    private static NMirageCreatureFx? _active;

    private static bool Available => !TestMode.IsOn
        && SaveManager.Instance.PrefsSave.FastMode != FastModeType.Instant
        && NCombatRoom.Instance?.BackCombatVfxContainer != null;

    private sealed class HoloTween
    {
        public float Current;
        public float From;
        public float Target;
        public float Elapsed;
        public float Duration;
    }

    private sealed class WrappedVisual
    {
        public required Creature Entity;
        public required NCreature Host;
        public required CanvasGroup Group;
        public required ShaderMaterial Material;
    }

    private readonly Dictionary<Creature, HoloTween> _holoTweens = [];
    private readonly Dictionary<NCreatureVisuals, WrappedVisual> _wrapped = [];
    private readonly List<Creature> _finishedTweens = [];
    private readonly List<NCreatureVisuals> _staleVisuals = [];

    private Shader? _shader;
    private float _globalOutlineAlpha;
    private float _globalOutlinePx = 2.4f;

    /// <summary>更新本地蜃楼滤镜驱动的全场角色白色外描边参数。</summary>
    public static void SetGlobalOutline(float alpha, float px)
    {
        if (alpha <= 0.001f || CombatManager.Instance.IsOverOrEnding)
        {
            if (_active != null && GodotObject.IsInstanceValid(_active))
            {
                _active._globalOutlineAlpha = 0f;
            }
            return;
        }

        NMirageCreatureFx? fx = EnsureActive();
        if (fx == null) return;
        fx._globalOutlineAlpha = Mathf.Clamp(alpha, 0f, 1f);
        fx._globalOutlinePx = px;
        fx.SyncCreatures();
    }

    /// <summary>关闭本地角色白色外描边（若仍有全息过渡进行中则保留节点继续驱动）。</summary>
    public static void ClearGlobalOutline()
    {
        if (_active == null || !GodotObject.IsInstanceValid(_active)) return;
        _active._globalOutlineAlpha = 0f;
        _active.SyncCreatures();
    }

    /// <summary>玩家被贝子接管时调用：在 <paramref name="seconds"/> 秒内渐变切换为全息影像材质（全队伍可见）。</summary>
    public static void FadeInTakeoverHolo(Creature target, float seconds = DefaultHoloTransitionSeconds)
    {
        if (target.IsDead || CombatManager.Instance.IsOverOrEnding) return;
        NMirageCreatureFx? fx = EnsureActive();
        if (fx == null) return;
        fx.StartHoloTween(target, targetMix: 1f, seconds);
    }

    /// <summary>贝子出牌流程结束后调用：在 <paramref name="seconds"/> 秒内平滑恢复原材质（全队伍可见）。</summary>
    public static void FadeOutTakeoverHolo(Creature target, float seconds = DefaultHoloTransitionSeconds)
    {
        if (_active == null || !GodotObject.IsInstanceValid(_active)) return;
        _active.StartHoloTween(target, targetMix: 0f, seconds);
    }

    /// <summary>角色死亡前立刻解包还原，避免 <c>NMonsterDeathVfx</c> 移走子节点时留下空白 CanvasGroup。</summary>
    public static void DetachCreature(Creature target)
    {
        if (_active == null || !GodotObject.IsInstanceValid(_active)) return;
        _active.DetachSingleCreature(target);
    }

    /// <summary>战斗结束时立刻清理全部角色包裹并还原节点层级。</summary>
    public static void ClearAll()
    {
        if (_active == null) return;
        NMirageCreatureFx fx = _active;
        _active = null;
        if (GodotObject.IsInstanceValid(fx))
        {
            fx.RestoreAll();
            fx.QueueFreeSafely();
        }
    }

    public override void _Process(double delta)
    {
        if (CombatManager.Instance.IsOverOrEnding)
        {
            RestoreAll();
            if (_active == this) _active = null;
            this.QueueFreeSafely();
            return;
        }

        AdvanceTweens((float)delta);
        SyncCreatures();

        if (_globalOutlineAlpha <= 0.001f && _holoTweens.Count == 0 && _wrapped.Count == 0)
        {
            if (_active == this) _active = null;
            this.QueueFreeSafely();
        }
    }

    public override void _ExitTree()
    {
        RestoreAll();
        if (_active == this)
        {
            _active = null;
        }
    }

    private static NMirageCreatureFx? EnsureActive()
    {
        if (!Available) return null;

        NCombatRoom room = NCombatRoom.Instance!;
        if (_active != null
            && GodotObject.IsInstanceValid(_active)
            && _active.GetParent() == room.BackCombatVfxContainer)
        {
            return _active;
        }

        Shader? shader = ResourceLoader.Load<Shader>(ShaderPath);
        if (shader == null)
        {
            Log.Error($"[TouhouAncients] 缺少角色描边/全息着色器：{ShaderPath}");
            return null;
        }

        var fx = new NMirageCreatureFx
        {
            Name = NodeName,
            _shader = shader,
        };
        room.BackCombatVfxContainer.AddChild(fx);
        _active = fx;
        return fx;
    }

    private void StartHoloTween(Creature target, float targetMix, float seconds)
    {
        if (!_holoTweens.TryGetValue(target, out HoloTween? tween))
        {
            if (targetMix <= 0.001f) return;
            tween = new HoloTween { Current = 0f };
            _holoTweens[target] = tween;
        }

        tween.From = tween.Current;
        tween.Target = Mathf.Clamp(targetMix, 0f, 1f);
        tween.Elapsed = 0f;
        tween.Duration = Mathf.Max(0.05f, seconds);
        SyncCreatures();
    }

    private void AdvanceTweens(float dt)
    {
        if (_holoTweens.Count == 0) return;

        _finishedTweens.Clear();
        foreach ((Creature creature, HoloTween tween) in _holoTweens)
        {
            if (creature.IsDead)
            {
                _finishedTweens.Add(creature);
                continue;
            }

            if (tween.Duration > 0f)
            {
                tween.Elapsed += dt;
                float t = Mathf.Clamp(tween.Elapsed / tween.Duration, 0f, 1f);
                float smooth = t * t * (3f - 2f * t);
                tween.Current = Mathf.Lerp(tween.From, tween.Target, smooth);
                if (t >= 1f)
                {
                    tween.Current = tween.Target;
                    tween.Duration = 0f;
                }
            }

            if (tween.Duration <= 0f && tween.Target <= 0.001f && tween.Current <= 0.001f)
            {
                _finishedTweens.Add(creature);
            }
        }

        foreach (Creature done in _finishedTweens)
        {
            _holoTweens.Remove(done);
        }
    }

    private void SyncCreatures()
    {
        if (_shader == null) return;
        NCombatRoom? room = NCombatRoom.Instance;
        if (room == null || !GodotObject.IsInstanceValid(room))
        {
            RestoreAll();
            return;
        }

        var activeVisuals = new HashSet<NCreatureVisuals>();
        foreach (NCreature creature in room.CreatureNodes)
        {
            if (creature == null || !GodotObject.IsInstanceValid(creature)) continue;
            if (creature.Entity.IsDead || creature.IsPlayingDeathAnimation) continue;

            NCreatureVisuals? visuals = creature.Visuals;
            if (visuals == null || !GodotObject.IsInstanceValid(visuals)) continue;

            float holoMix = _holoTweens.TryGetValue(creature.Entity, out HoloTween? tw) ? tw.Current : 0f;
            bool needed = _globalOutlineAlpha > 0.001f || holoMix > 0.001f;
            if (!needed) continue;

            if (!_wrapped.TryGetValue(visuals, out WrappedVisual? entry))
            {
                // 只包裹直接挂在 NCreature 下的视觉节点，不打断其它外部结构
                if (visuals.GetParent() != creature) continue;

                var mat = new ShaderMaterial { Shader = _shader };
                var group = new CanvasGroup
                {
                    Name = WrapperName,
                    FitMargin = GroupMargin,
                    ClearMargin = GroupMargin,
                    Material = mat,
                    ZIndex = 0,
                };
                creature.AddChild(group);
                creature.MoveChild(group, 0);
                visuals.Reparent(group, keepGlobalTransform: false);

                entry = new WrappedVisual
                {
                    Entity = creature.Entity,
                    Host = creature,
                    Group = group,
                    Material = mat,
                };
                _wrapped[visuals] = entry;
            }
            else if (!GodotObject.IsInstanceValid(entry.Group))
            {
                _wrapped.Remove(visuals);
                continue;
            }

            activeVisuals.Add(visuals);
            Vector2 gs = visuals.GlobalScale;
            float meanScale = Mathf.Max((Mathf.Abs(gs.X) + Mathf.Abs(gs.Y)) * 0.5f, 0.2f);
            entry.Material.SetShaderParameter(ParamOutlineAlpha, _globalOutlineAlpha);
            entry.Material.SetShaderParameter(ParamOutlinePx, _globalOutlinePx);
            entry.Material.SetShaderParameter(ParamHoloMix, holoMix);
            entry.Material.SetShaderParameter(ParamEffectScale, meanScale);
        }

        _staleVisuals.Clear();
        foreach (NCreatureVisuals visuals in _wrapped.Keys)
        {
            if (!GodotObject.IsInstanceValid(visuals) || !activeVisuals.Contains(visuals))
            {
                _staleVisuals.Add(visuals);
            }
        }

        foreach (NCreatureVisuals visuals in _staleVisuals)
        {
            UnwrapSingle(visuals);
            _wrapped.Remove(visuals);
        }
    }

    private void DetachSingleCreature(Creature target)
    {
        _holoTweens.Remove(target);
        _staleVisuals.Clear();
        foreach ((NCreatureVisuals visuals, WrappedVisual entry) in _wrapped)
        {
            if (entry.Entity == target)
            {
                _staleVisuals.Add(visuals);
            }
        }

        foreach (NCreatureVisuals visuals in _staleVisuals)
        {
            UnwrapSingle(visuals);
            _wrapped.Remove(visuals);
        }
    }

    private void RestoreAll()
    {
        _globalOutlineAlpha = 0f;
        foreach (NCreatureVisuals visuals in _wrapped.Keys)
        {
            UnwrapSingle(visuals);
        }

        _wrapped.Clear();
        _holoTweens.Clear();
    }

    private void UnwrapSingle(NCreatureVisuals visuals)
    {
        if (!_wrapped.TryGetValue(visuals, out WrappedVisual? entry)) return;

        bool visualsValid = GodotObject.IsInstanceValid(visuals);
        bool hostValid = GodotObject.IsInstanceValid(entry.Host);
        bool groupValid = GodotObject.IsInstanceValid(entry.Group);

        if (visualsValid && hostValid && groupValid && visuals.GetParent() == entry.Group)
        {
            visuals.Reparent(entry.Host, keepGlobalTransform: false);
            entry.Host.MoveChild(visuals, 0);
        }

        if (groupValid)
        {
            // 当帧同步移出场景树再释放，彻底杜绝空 CanvasGroup 白块残留
            entry.Group.Visible = false;
            entry.Group.GetParent()?.RemoveChild(entry.Group);
            entry.Group.QueueFree();
        }
    }
}
