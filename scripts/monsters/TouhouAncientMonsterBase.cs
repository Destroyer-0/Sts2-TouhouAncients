using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Godot;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace TouhouAncients.Scripts.monsters;

public abstract class TouhouAncientMonsterBase : CustomMonsterModel
{
    private NCreature? _spriteOwnerNode;
    private AnimatedSprite2D? _sprite;
    private Node2D? _bodyOriginNode;
    private Vector2 _bodyInitialPosition;
    private Tween? _bodyMoveTween;
    private CancellationTokenSource? _moveCts;
    private MonsterAnimationStateMachine? _animationMachine;

    /// <summary>
    /// 是否拥有帧动画（AnimatedSprite2D）。
    /// 纯静态贴图怪物（如奇幻蘑菇）应重写为 false，跳过所有 AnimatedSprite2D 相关处理。
    /// </summary>
    protected virtual bool HasAnimation => true;

    /// <summary>
    /// 是否为挑战本体（主怪）。
    /// 召唤的随从（如奇幻蘑菇）应重写为 false，用于图鉴金色标题等展示逻辑。
    /// </summary>
    public virtual bool IsPrimaryMonster => true;

    /// <summary>
    /// Boss 的固定初始生命值。最小生命与最大生命统一使用此值。
    /// </summary>
    protected abstract int InitialHp { get; }

    public override int MinInitialHp => InitialHp;

    public override int MaxInitialHp => InitialHp;

    /// <summary>
    /// 当前幕号（从 1 开始，第二幕为 2，第三幕为 3）。
    /// 通过怪物自身的 Creature 获取战斗状态中的幕号；
    /// canonical 实例（资源加载 GetIntents、图鉴预览等）无法获取时返回 -1，此时按幕取值回退到默认值。
    /// 注意：本属性不能用于 <see cref="InitialHp"/>——Creature 构造函数读取 MinInitialHp/MaxInitialHp
    /// 时 Monster.Creature 尚未绑定（构造函数在读取 HP 之后才设置），且 CombatManager 的 _state
    /// 也在 creatures 创建之后（SetUpCombat）才设置，因此 HP 只能在 AfterAddedToRoom 中按幕调整。
    /// </summary>
    protected int CurrentActNumber
    {
        get
        {
            if (!base.IsMutable) return -1;
            try
            {
                return base.Creature.CombatState?.RunState.CurrentActIndex + 1 ?? -1;
            }
            catch (InvalidOperationException)
            {
                // canonical 实例 / 图鉴 SetUpForCombat 阶段：Creature 尚未绑定，回退到默认值
                return -1;
            }
        }
    }

    /// <summary>
    /// 按当前幕号返回对应数值：actValues 中与当前幕匹配的条目生效，
    /// 未配置的幕（或无法获取幕号的环境）回退到 fallback。
    /// 约定：fallback 使用角色最早出现的幕的数值（如魔理沙最早在第二幕出现，
    /// 默认即为第二幕数值），后续幕（如第三幕）再额外配置更高数值。
    /// 注意：使用按幕数值的 Intent 请改用延迟求值构造（如 new SingleAttackIntent(() => Damage)），
    /// 避免在 canonical 实例的 GenerateMoveStateMachine 中提前求值导致无法区分幕。
    /// </summary>
    protected int GetActValue(int fallback, params (int actNumber, int value)[] actValues)
    {
        int actNumber = CurrentActNumber;
        foreach ((int act, int value) in actValues)
        {
            if (act == actNumber) return value;
        }
        return fallback;
    }

    /// <summary>
    /// 按幕数覆写初始生命：将怪物的最大生命与当前生命设为指定幕的数值，
    /// 并重新应用多人模式血量缩放（生命 × 玩家数 × 幕缩放系数）。
    /// 必须在 <see cref="AfterAddedToRoom"/> 中调用——Creature 构造函数读取
    /// MinInitialHp/MaxInitialHp 时 CombatState 尚未绑定、无法获取幕号，
    /// 而多人缩放已在 CombatState.CreateCreature 时基于默认生命执行过，
    /// 此处覆写后若不重新缩放，多人翻倍的生命会被重置为固定值。
    /// 内部通过原版 ScaleMonsterHpForMultiplayer 缩放，单机（playerCount == 1）自动跳过。
    /// </summary>
    /// <param name="actHp">当前幕的目标生命值。</param>
    protected void SetActInitialHp(int actHp)
    {
        base.Creature.SetMaxHpInternal(actHp);
        base.Creature.SetCurrentHpInternal(actHp);

        if (base.Creature.CombatState is { } combatState)
        {
            base.Creature.ScaleMonsterHpForMultiplayer(
                combatState.Encounter,
                combatState.Players.Count,
                combatState.RunState.CurrentActIndex);
        }
    }

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Magic;

    public override NCreatureVisuals? CreateCustomVisuals()
    {
        string scenePath = $"res://scenes/creature_visuals/{GetType().Name}.tscn";
        return NodeFactory<NCreatureVisuals>.CreateFromScene(scenePath);
    }

    /// <summary>
    /// 当前还活着的显示精灵（AnimatedSprite2D）；需要额外节点（如 AnimationPlayer）的怪可基于它继续查找。
    /// 怪物模型的生命周期比显示节点长：节点可能被回收（灾厄处决会把显示节点渐隐后 QueueFree），
    /// 也可能被重建，因此这里不长期持有节点，而是"取当前节点 → 取精灵"并缓存当次结果，
    /// 命中缓存只需一次 IsInstanceValid；节点换人或缓存失效时重新解析，解析不到返回 null（调用方静默跳过）。
    /// 这是全类型内唯一判断显示节点存活的地方，其余代码一律通过本属性访问显示节点。
    /// </summary>
    protected AnimatedSprite2D? Sprite
    {
        get
        {
            // 无帧动画的怪物（纯静态贴图）没有 AnimatedSprite2D
            if (!HasAnimation)
                return null;

            NCreature? creatureNode = base.Creature.GetCreatureNode();
            if (_spriteOwnerNode == creatureNode && GodotObject.IsInstanceValid(_sprite))
                return _sprite;

            _spriteOwnerNode = creatureNode;
            _sprite = creatureNode != null && GodotObject.IsInstanceValid(creatureNode)
                ? creatureNode.Visuals.GetCurrentBody() as AnimatedSprite2D
                : null;

            return _sprite;
        }
    }

    /// <summary>
    /// 动画状态机（懒构建）。子类通过 <see cref="ConfigureAnimationStateMachine"/> 注册自定义动画状态；
    /// 所有动画控制统一走 Anim.Trigger / Anim.TriggerLoop。
    /// 状态机不持有精灵，改为每次向 <see cref="Sprite"/> 解析，显示节点被回收或重建都能自动跟上。
    /// </summary>
    protected MonsterAnimationStateMachine Anim
    {
        get
        {
            if (_animationMachine == null)
            {
                _animationMachine = new MonsterAnimationStateMachine(() => Sprite)
                {
                    IsDeathLocked = () => IsDeathAnimationLocked,
                };
                // 默认状态表：idle 循环；hurt 插播一次性（播完由状态机内部恢复到被打断前动画）；die 一次性
                _animationMachine.RegisterLoop("idle");
                _animationMachine.RegisterOneShot("hurt", restoresPreviousOnFinish: true);
                _animationMachine.RegisterOneShot("die");
                ConfigureAnimationStateMachine(_animationMachine);
            }
            return _animationMachine;
        }
    }

    /// <summary>
    /// 子类在此注册自定义动画状态（循环 / 一次性 / 完成转移 / 进入退出钩子）。
    /// 例如：animationMachine.RegisterLoop("dash"); animationMachine.RegisterOneShot("throw");
    /// </summary>
    protected virtual void ConfigureAnimationStateMachine(MonsterAnimationStateMachine animationMachine) { }

    /// <summary>
    /// 死后仍要播非 die 动画时返回 true（例如紫苑双生倒地等待复活）。
    /// </summary>
    protected virtual bool ShouldKeepAnimatingWhileDead => false;

    private bool IsCreatureDead
    {
        get
        {
            if (!IsMutable)
                return false;
            try
            {
                return Creature.IsDead;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }
    }

    /// <summary>
    /// 死后锁定为 die，忽略 hurt / idle / 技能动画。
    /// </summary>
    protected bool IsDeathAnimationLocked => HasAnimation && IsCreatureDead && !ShouldKeepAnimatingWhileDead;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        if (Creature.GetCreatureNode()?.Visuals?.GetCurrentBody() is { } body && GodotObject.IsInstanceValid(body))
            CaptureOrGetBodyInitialPosition(body);
    }

    public override async Task BeforeDeath(Creature creature)
    {
        await base.BeforeDeath(creature);
        if (creature != Creature || !HasAnimation)
            return;

        if (Creature.GetCreatureNode() == null)
            return;

        StopBodyMoveAndResetPosition();
        if (!ShouldKeepAnimatingWhileDead)
            Anim.Trigger("die");
    }

    /// <summary>
    /// 让被死亡机制保留（未移除）的显示节点补播原版死亡风化并回收。
    /// 帧动画/静态贴图怪物没有 spine animator，原版靠 TriggerAnim("Dead") 的兜底会落空，只能手动补。
    /// 节点不存在时静默跳过。
    /// </summary>
    protected void FadeRetainedVisual()
    {
        NCombatRoom? combatRoom = NCombatRoom.Instance;
        NCreature? creatureNode = combatRoom?.GetCreatureNode(Creature);
        if (combatRoom == null || creatureNode == null || !GodotObject.IsInstanceValid(creatureNode))
            return;

        // shouldRemove=true 且 ShouldFadeAfterDeath 时，原版 AnimDie 会自动播 NMonsterDeathVfx
        creatureNode.StartDeathAnim(shouldRemove: true);
        combatRoom.RemoveCreatureNode(creatureNode);
    }

    /// <summary>
    /// 供子类位移 Tween 等待用（await tween.AwaitFinished(MoveCancellationToken)）。
    /// 死亡 / 创建新位移 Tween 时取消，防止协程卡死：
    /// Godot 的 Tween.Kill() 不触发 Finished 信号，若 Move 协程挂在 AwaitFinished 上会永远等待；
    /// 通过 CancellationToken 主动取消，等待方立即返回。
    /// </summary>
    protected CancellationToken MoveCancellationToken => _moveCts?.Token ?? CancellationToken.None;

    /// <summary>
    /// 本机玩家对应的显示节点。联机各端玩家布局不同（本机玩家恒排首位），演出落点必须按本机玩家定。
    /// 图鉴等没有玩家节点的场景返回 null，调用方据此走固定退化落点。
    /// </summary>
    protected NCreature? GetLocalPlayerNode(IReadOnlyList<Creature> targets)
    {
        foreach (Creature target in targets)
        {
            if (!LocalContext.IsMe(target)) continue;
            NCreature? node = target.GetCreatureNode();
            if (node != null) return node;
        }

        return null;
    }

    /// <summary>
    /// 当前可用于位移的 body 节点。怪物已死、节点/body 不存在或已失效时返回 null。
    /// 供子类位移动画统一防御判空，避免每个技能重复编写空引用检查。
    /// </summary>
    protected Node2D? CurrentBody
    {
        get
        {
            if (IsCreatureDead) return null;
            NCreature? node = Creature.GetCreatureNode();
            Node2D? body = node?.Visuals.GetCurrentBody();
            return node != null && body != null && GodotObject.IsInstanceValid(body) ? body : null;
        }
    }

    private Vector2 CaptureOrGetBodyInitialPosition(Node2D body)
    {
        if (!ReferenceEquals(_bodyOriginNode, body))
        {
            _bodyOriginNode = body;
            _bodyInitialPosition = body.Position;
        }
        return _bodyInitialPosition;
    }

    /// <summary>
    /// 创建绑定到显示节点的位移 Tween。节点不可用或怪物已死时返回 null（调用方静默跳过）；
    /// 死后会立刻杀掉并锁回原位，避免冲锋半路把尸体带走；
    /// 创建新 Tween 时取消旧的等待（多段位移 Tween 前一个被 Kill 也不会卡死等待方）。
    /// </summary>
    protected Tween? CreateBodyMoveTween(Node2D body)
    {
        _moveCts?.Cancel();
        _moveCts?.Dispose();
        _moveCts = new CancellationTokenSource();

        _bodyMoveTween?.Kill();

        if (!GodotObject.IsInstanceValid(body))
        {
            _bodyMoveTween = null;
            return null;
        }

        Vector2 initialPosition = CaptureOrGetBodyInitialPosition(body);
        if (IsCreatureDead)
        {
            body.Position = initialPosition;
            _bodyMoveTween = null;
            return null;
        }

        _bodyMoveTween = body.CreateTween();
        return _bodyMoveTween;
    }

    /// <summary>
    /// 安全地在 body 上执行一段位移 Tween 并等待 duration 秒。
    /// body 不可用或怪物已死时静默跳过（不崩溃、不卡死）。
    /// 回调签名：void setup(Node2D body, Tween tween)，在其中配置 TweenProperty / TweenMethod。
    /// </summary>
    protected async Task MoveBody(Action<Node2D, Tween> setupTween, float duration)
    {
        Node2D? body = CurrentBody;
        if (body == null) return;

        Tween? tween = CreateBodyMoveTween(body);
        if (tween == null) return;

        setupTween(body, tween);
        await Cmd.Wait(duration, MoveCancellationToken);
    }

    /// <summary>
    /// 安全地将 body 瞬移到指定局部位置。body 不可用或怪物已死时静默忽略。
    /// </summary>
    protected void SnapBodyPosition(Vector2 position)
    {
        Node2D? body = CurrentBody;
        if (body == null) return;
        SetBodyPosition(body, position);
    }

    /// <summary>
    /// 设置显示节点坐标。死后忽略写入，保持站位。
    /// </summary>
    protected void SetBodyPosition(Node2D body, Vector2 position)
    {
        if (!GodotObject.IsInstanceValid(body))
            return;

        Vector2 initialPosition = CaptureOrGetBodyInitialPosition(body);
        if (IsCreatureDead)
        {
            body.Position = initialPosition;
            return;
        }

        body.Position = position;
    }

    private void StopBodyMoveAndResetPosition()
    {
        // 死亡瞬间：所有等待中的位移 Tween 协程立即返回，防止协程卡死
        _moveCts?.Cancel();
        _moveCts?.Dispose();
        _moveCts = null;

        _bodyMoveTween?.Kill();
        _bodyMoveTween = null;

        Node2D? body = Creature.GetCreatureNode()?.Visuals?.GetCurrentBody();
        if (body != null && GodotObject.IsInstanceValid(body))
            body.Position = CaptureOrGetBodyInitialPosition(body);
    }

    internal void HandleHitAnimationTrigger()
    {
        if (!HasAnimation) return;
        Anim.HandleHit();
    }
}
