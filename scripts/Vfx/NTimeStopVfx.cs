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
/// 时停全屏滤镜：光圈从出手者脚下扩散，扫过处去色、波前反色，结束后渐回原色。
/// 冻结只关 <c>CombatSceneContainer</c> 的 ProcessMode——不能用 <c>GetTree().Paused</c>，
/// 那会连 <c>NRun._Process</c> 里的 NetService.Update 一起停掉，联机直接断包。
/// </summary>
public partial class NTimeStopVfx : ColorRect
{
    private const string NodeName = "TimeStopVfx";

    private const string ShaderPath = "res://shaders/time_stop.gdshader";

    /// <summary>光圈扩散用时（秒）。</summary>
    public const float ExpandSeconds = 0.45f;

    /// <summary>颜色恢复用时（秒）。</summary>
    public const float RecoverSeconds = 0.45f;

    private static readonly StringName ParamCenter = new("ring_center");

    private static readonly StringName ParamAspect = new("aspect");

    private static readonly StringName ParamRadius = new("ring_radius");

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

    private float _maxRadius = 1.2f;

    private bool _restored;

    private sealed class NodeState
    {
        public required NCreature Node;

        public required int ZIndex;

        public required Node.ProcessModeEnum ProcessMode;
    }

    /// <summary>建立滤镜并立即冻结场景（<see cref="ExpandAsync"/> 只负责光圈动画）。</summary>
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
        material.SetShaderParameter(ParamRadius, 0f);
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
        vfx._maxRadius = Mathf.Max(1.2f, FarCornerDistance(center, screen.X / Mathf.Max(1f, screen.Y)));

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

    /// <summary>光圈扩散完成时返回（此期间世界已冻结）。</summary>
    public async Task ExpandAsync()
    {
        await DriveAsync(0f, _maxRadius, ExpandSeconds, ParamRadius, easeOut: true);
    }

    /// <summary>渐回原色并解冻；无论成功与否都会清理。</summary>
    public async Task ReleaseAsync()
    {
        try
        {
            await DriveAsync(0f, 1f, RecoverSeconds, ParamRecover, easeOut: false);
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

    private async Task DriveAsync(float from, float to, float seconds, StringName param, bool easeOut)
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
            float t = Mathf.Clamp(elapsed / seconds, 0f, 1f);
            Set(param, Mathf.Lerp(from, to, easeOut ? 1f - (1f - t) * (1f - t) : t * t));
        }

        Set(param, to);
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

    private static float FarCornerDistance(Vector2 center, float aspect)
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
