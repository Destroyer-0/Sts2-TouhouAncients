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

        var vfx = new NTimeStopVfx
        {
            Name = NodeName,
            Material = material,
            MouseFilter = MouseFilterEnum.Ignore,
            // 与 CombatSceneContainer 同层但排在它之后 → 盖住场景，仍被 CombatVfxContainer(-9) 盖住
            ZIndex = -10,
            ProcessMode = ProcessModeEnum.Always,
            _material = material,
        };
        vfx.SetAnchorsPreset(LayoutPreset.TopLeft);
        vfx.Position = Vector2.Zero;
        vfx.Size = screen;
        vfx._maxRadius = Mathf.Max(1.2f, FarCornerDistance(center, screen.X / Mathf.Max(1f, screen.Y)));

        // 回读点必须是滤镜的「前一个同层节点」：做成子节点会被算成 -11，
        // 抓到的是比场景更底层的背景，再把背景糊上去就会盖掉怪物与血条。
        var capture = new BackBufferCopy
        {
            Name = "TimeStopCapture",
            CopyMode = BackBufferCopy.CopyModeEnum.Viewport,
            ZIndex = -10,
        };
        room.AddChildSafely(capture);
        vfx._capture = capture;

        room.AddChildSafely(vfx);
        vfx.Freeze(actor);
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

    private void Freeze(Player actor)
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

            // 抬到滤镜之上，玩家保持彩色
            if (entity.IsPlayer)
            {
                node.ZIndex = 1;
            }

            RaiseHealthBar(node);

            // 只有出手者与本机玩家继续动，其余定住
            if (entity == actorCreature || (local != null && entity == local.Creature))
            {
                node.ProcessMode = ProcessModeEnum.Always;
            }
        }
    }

    /// <summary>血条单独抬到滤镜之上：只抬 <c>%HealthBar</c>，怪物本体保持黑白。</summary>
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

        // 相对父节点 → 有效 -9，与 CombatVfxContainer 同层（VFX 在后，仍盖在血条上）
        bar.ZIndex = 1;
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
