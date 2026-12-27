using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.relics;

/// <summary>迷你核弹头</summary>
[Pool(typeof(EventRelicPool))]
public class MiniNuclearWarhead : TouhouAncientRelics
{
    private const int TriggerTurn = 6;
    private const decimal SelfDamage = 10m;
    private const decimal EnemyDamage = 40m;
    private const decimal WeakAmount = 2m;

    private bool _triggered;

    public override bool ShowCounter => DisplayAmount > -1;

    public override int DisplayAmount
    {
        get
        {
            if (IsCanonical || !CombatManager.Instance.IsInProgress || _triggered) return -1;
            int turn = Owner.PlayerCombatState.TurnNumber;
            return turn <= TriggerTurn ? turn : -1;
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Turn", TriggerTurn),
        new DynamicVar("SelfDamage", SelfDamage),
        new DamageVar(EnemyDamage, ValueProp.Unpowered),
        new PowerVar<WeakPower>(WeakAmount)
    ];

    public override Task BeforeCombatStart()
    {
        _triggered = false;
        Status = RelicStatus.Normal;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _triggered = false;
        Status = RelicStatus.Normal;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature)) return Task.CompletedTask;
        Status = Owner.PlayerCombatState.TurnNumber == TriggerTurn && !_triggered ? RelicStatus.Active : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner.Creature) || _triggered) return;
        if (Owner.PlayerCombatState.TurnNumber != TriggerTurn) return;

        _triggered = true;
        Status = RelicStatus.Normal;
        InvokeDisplayAmountChanged();
        Flash();

        await CreatureCmd.Damage(choiceContext, Owner.Creature, SelfDamage, ValueProp.Unpowered, null, null, null);
        var enemies = Owner.Creature.CombatState?.HittableEnemies.ToList() ?? [];
        if (enemies.Count > 0)
        {
            await CreatureCmd.Damage(choiceContext, enemies, EnemyDamage, ValueProp.Unpowered, Owner.Creature, null, null);
            var alive = enemies.Where(e => !e.IsDead).ToList();
            if (alive.Count > 0)
            {
                await PowerCmd.Apply<WeakPower>(choiceContext, alive, WeakAmount, Owner.Creature, null);
            }
        }
    }
}
