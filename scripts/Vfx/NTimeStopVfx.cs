using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 时停全屏滤镜：反色波纹从出手者向外扩散，收回后留下去色效果，结束时渐回原色。
/// 冻结只关 <c>CombatSceneContainer</c> 的 ProcessMode——不能用 <c>GetTree().Paused</c>，
/// 那会连 <c>NRun._Process</c> 里的 NetService.Update 一起停掉，联机直接断包。
/// </summary>
public partial class NTimeStopVfx : ColorRect
{
    private const string NodeName = "TimeStopVfx";

    private const string ShaderPath = "res://shaders/time_stop.gdshader";

    private const string WatchPath = "res://images/vfx/time_warp.png";

    /// <summary>光圈扩散用时（秒）。</summary>
    public const float ExpandSeconds = 0.65f;

    internal const float WaveSeconds = ExpandSeconds + 0.30f;

    private const float WatchSeconds = 1f;

    /// <summary>颜色恢复用时（秒）。</summary>
    public const float RecoverSeconds = 0.45f;

    private static readonly StringName ParamCenter = new("ring_center");

    private static readonly StringName ParamAspect = new("aspect");

    private static readonly StringName ParamWavePhase = new("wave_phase");

    private static readonly StringName ParamRecover = new("recover");

    /// <summary>同一时刻只允许一个时停（多人时各玩家结算顺序执行）。</summary>
    private static NTimeStopVfx? _active;

    /// <summary>可见性条件：非测试、非 Instant 快进、处于战斗房间。</summary>
    public static bool Available => !TestMode.IsOn
        && SaveManager.Instance.PrefsSave.FastMode != FastModeType.Instant
        && NCombatRoom.Instance != null;

    private readonly List<NodeState> _states = [];

    private readonly List<(Control Node, int ZIndex)> _bars = [];

    private ShaderMaterial? _material;

    private BackBufferCopy? _capture;

    private Control? _scene;

    private Node.ProcessModeEnum _sceneProcessMode;

    private Control? _vfxContainer;

    private int _vfxContainerZIndex;

    private bool _restored;

    private sealed class NodeState
    {
        public required NCreature Node;

        public required int ZIndex;

        public required Node.ProcessModeEnum ProcessMode;
    }

    /// <summary>建立滤镜并立即冻结场景。</summary>
    public static NTimeStopVfx? Create(Player actor)
    {
        if (!Available)
        {
            return null;
        }

        NCombatRoom room = NCombatRoom.Instance!;
        Shader? shader = ResourceLoader.Load<Shader>(ShaderPath);
        if (shader == null)
        {
            Log.Error($"[TouhouAncients] 时停滤镜缺少着色器：{ShaderPath}");
            return null;
        }

        if (_active != null && GodotObject.IsInstanceValid(_active))
        {
            _active.Dismiss();
        }

        Vector2 screen = room.GetViewport().GetVisibleRect().Size;
        Vector2 center = CenterOn(room, actor, screen);
        var material = new ShaderMaterial { Shader = shader };
        material.SetShaderParameter(ParamCenter, center);
        material.SetShaderParameter(ParamAspect, screen.X / Mathf.Max(1f, screen.Y));
        material.SetShaderParameter(ParamWavePhase, 0f);
        material.SetShaderParameter(ParamRecover, 0f);

        int sceneZ = room.SceneContainer?.ZIndex ?? -10;
        // 严格分层：背景(-30)/压平的敌人(-10) < 回读(-9) < 滤镜(-8) < 玩家与血条(-5) < 战斗VFX/UI(0)
        int captureZ = sceneZ + 1;
        int filterZ = sceneZ + 2;

        var vfx = new NTimeStopVfx
        {
            Name = NodeName,
            Material = material,
            MouseFilter = MouseFilterEnum.Ignore,
            ZIndex = filterZ,
            ProcessMode = ProcessModeEnum.Always,
            _material = material,
        };
        vfx.SetAnchorsPreset(LayoutPreset.TopLeft);
        vfx.Position = Vector2.Zero;
        vfx.Size = screen;

        var capture = new BackBufferCopy
        {
            Name = "TimeStopCapture",
            CopyMode = BackBufferCopy.CopyModeEnum.Viewport,
            ZIndex = captureZ,
        };
        room.AddChildSafely(capture);
        vfx._capture = capture;

        room.AddChildSafely(vfx);
        vfx.Freeze(actor, sceneZ);
        _active = vfx;
        return vfx;
    }

    /// <summary>怀表与波纹同时出现，波纹收回后开始出刀。</summary>
    public async Task ExpandAsync()
    {
        PlayWatch();
        await DriveAsync(WaveSeconds, ParamWavePhase, WavePhaseAt);
    }

    internal static float WavePhaseAt(float seconds)
    {
        if (seconds >= WaveSeconds) return 2f;
        if (seconds < ExpandSeconds)
        {
            float remaining = 1f - seconds / ExpandSeconds;
            return 1f - remaining * remaining;
        }

        float t = (seconds - ExpandSeconds) / (WaveSeconds - ExpandSeconds);
        return 1f + t * t;
    }

    internal static float RecoveryAt(float seconds)
    {
        float t = Mathf.Clamp(seconds / RecoverSeconds, 0f, 1f);
        return t * t;
    }

    private void PlayWatch()
    {
        if (ResourceLoader.Load<Texture2D>(WatchPath) is not { } texture)
        {
            return;
        }

        // 在滤镜与战斗 UI 之间绘制，随滤镜一起清理。
        var watch = new Sprite2D
        {
            Name = "TimeWarpWatch",
            Texture = texture,
            ZAsRelative = false,
            ZIndex = -1,
        };
        // AddChildSafely 可能延迟入树，入树后才能创建绑定到怀表的 Tween。
        watch.Ready += () =>
        {
            void Animate(float seconds) => UpdateWatch(watch, Size, seconds);
            Animate(0f);
            Tween tween = watch.CreateTween();
            tween.TweenMethod(Callable.From<float>(Animate), 0f, WatchSeconds, WatchSeconds);
            tween.TweenCallback(Callable.From(watch.QueueFree));
        };
        this.AddChildSafely(watch);
    }

    internal static void UpdateWatch(Sprite2D watch, Vector2 size, float seconds)
    {
        watch.Visible = seconds >= 0f && seconds < WatchSeconds;
        if (!watch.Visible) return;

        // 第一圈上升并回落，第二圈按原版的五次平滑曲线淡出。
        float turns = 2f * seconds / WatchSeconds;
        float t = Mathf.Max(0f, 1f - turns);
        float y = 0.3f + 0.7f * t * t * (3f * t - 2f);
        float a = Mathf.Min(2f - turns, 1f);
        watch.Position = new Vector2(size.X * 0.5f, size.Y * y);
        watch.Scale = Vector2.One * (3f * size.Y / 1080f);
        watch.Rotation = Mathf.Tau * turns;
        watch.Modulate = new Color(1f, 1f, 1f, a * a * a * (a * (6f * a - 15f) + 10f));
    }

    /// <summary>渐回原色并解冻；无论成功与否都会清理。</summary>
    public async Task ReleaseAsync()
    {
        try
        {
            await DriveAsync(RecoverSeconds, ParamRecover, RecoveryAt);
        }
        finally
        {
            Dismiss();
        }
    }

    public override void _ExitTree()
    {
        // 战斗中断/切场景时也必须解冻，回读节点是兄弟节点要自己收
        Restore();
        FreeCapture();
    }

    private void FreeCapture()
    {
        if (_capture != null && GodotObject.IsInstanceValid(_capture))
        {
            _capture.QueueFreeSafely();
        }

        _capture = null;
    }

    private void Dismiss()
    {
        Restore();
        if (_active == this)
        {
            _active = null;
        }

        FreeCapture();

        if (GodotObject.IsInstanceValid(this))
        {
            this.QueueFreeSafely();
        }
    }

    private async Task DriveAsync(float seconds, StringName param, Func<float, float> valueAt)
    {
        float elapsed = 0f;
        while (elapsed < seconds)
        {
            float delta;
            try
            {
                delta = await this.AwaitProcessFrame();
            }
            catch (Exception ex) when (ex is OperationCanceledException or TaskCanceledException)
            {
                return;
            }

            elapsed += delta;
            UpdateScreenSize();
            Set(param, valueAt(elapsed));
        }
    }

    private void Set(StringName param, float value)
    {
        if (_material != null && GodotObject.IsInstanceValid(_material))
        {
            _material.SetShaderParameter(param, value);
        }
    }

    private void UpdateScreenSize()
    {
        Vector2? screen = GetViewport()?.GetVisibleRect().Size;
        if (screen is not { X: > 1f, Y: > 1f } size)
        {
            return;
        }

        Size = size;
        Set(ParamAspect, size.X / size.Y);
    }

    private void Freeze(Player actor, int sceneZ)
    {
        NCombatRoom? room = NCombatRoom.Instance;
        if (room == null || !GodotObject.IsInstanceValid(room))
        {
            return;
        }

        _scene = room.SceneContainer;
        if (_scene != null && GodotObject.IsInstanceValid(_scene))
        {
            _sceneProcessMode = _scene.ProcessMode;
            _scene.ProcessMode = ProcessModeEnum.Disabled;
        }

        _vfxContainer = room.CombatVfxContainer;
        if (_vfxContainer != null && GodotObject.IsInstanceValid(_vfxContainer))
        {
            _vfxContainerZIndex = _vfxContainer.ZIndex;
            _vfxContainer.ZIndex = Math.Max(_vfxContainerZIndex, sceneZ + 6);
        }

        Creature actorCreature = actor.Creature;
        Player? local = LocalContext.GetMe(actorCreature.CombatState);

        foreach (NCreature node in room.CreatureNodes)
        {
            Creature entity = node.Entity;
            _states.Add(new NodeState
            {
                Node = node,
                ZIndex = node.ZIndex,
                ProcessMode = node.ProcessMode,
            });

            // 实机里 NCreature 默认自带 z=10(有效 0)，敌人须压回 0(有效 -10) 才能吃滤镜，玩家与血条放 -5
            if (entity.IsPlayer)
            {
                node.ZIndex = 5;
            }
            else
            {
                node.ZIndex = 0;
                RaiseHealthBar(node);
            }

            // 只有出手者与本机玩家继续动，其余定住
            if (entity == actorCreature || (local != null && entity == local.Creature))
            {
                node.ProcessMode = ProcessModeEnum.Always;
            }
        }
    }

    /// <summary>血条单独抬到滤镜之上：只抬 <c>%HealthBar</c>，怪物本体留在滤镜下变灰。</summary>
    private void RaiseHealthBar(NCreature node)
    {
        if (node.GetNodeOrNull<Control>("%HealthBar") is not { } bar)
        {
            return;
        }

        if (!_bars.Any(b => b.Node == bar))
        {
            _bars.Add((bar, bar.ZIndex));
        }

        // 相对压平后的敌人节点(-10) → 有效 -5，高于滤镜(-8)、低于 CombatVfxContainer/UI(0)
        bar.ZIndex = 5;
    }

    private void Restore()
    {
        if (_restored)
        {
            return;
        }

        _restored = true;

        if (_scene != null && GodotObject.IsInstanceValid(_scene))
        {
            _scene.ProcessMode = _sceneProcessMode;
        }

        if (_vfxContainer != null && GodotObject.IsInstanceValid(_vfxContainer))
        {
            _vfxContainer.ZIndex = _vfxContainerZIndex;
        }
        _vfxContainer = null;

        foreach (NodeState state in _states)
        {
            if (!GodotObject.IsInstanceValid(state.Node))
            {
                continue;
            }

            state.Node.ZIndex = state.ZIndex;
            state.Node.ProcessMode = state.ProcessMode;
        }

        _states.Clear();

        foreach ((Control bar, int zIndex) in _bars)
        {
            if (GodotObject.IsInstanceValid(bar))
            {
                bar.ZIndex = zIndex;
            }
        }

        _bars.Clear();
    }

    private static Vector2 CenterOn(NCombatRoom room, Player actor, Vector2 screen)
    {
        NCreature? node = room.GetCreatureNode(actor.Creature);
        if (node == null || !GodotObject.IsInstanceValid(node))
        {
            return new Vector2(0.5f, 0.5f);
        }

        Vector2 center = node.GetGlobalRect().GetCenter();
        return new Vector2(center.X / Mathf.Max(1f, screen.X), center.Y / Mathf.Max(1f, screen.Y));
    }
}
