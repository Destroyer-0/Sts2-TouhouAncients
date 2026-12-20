using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 天穹裙带：受到来自敌人的伤害时减少10，并记录实际减少量。
/// 下回合结束时受到记录层数的伤害并清空计数。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class FirmamentSash : TouhouAncientRelics
{
    private int mitigationTotal;

    private int MitigationTotal
    {
        get => mitigationTotal;
        set
        {
            AssertMutable();
            mitigationTotal = value;
            base.Status = mitigationTotal > 0 ? RelicStatus.Active : RelicStatus.Normal;
            InvokeDisplayAmountChanged();
        }
    }

    public override bool ShowCounter => DisplayAmount > -1;
    
    public override int DisplayAmount
    {
        get
        {
            if (!CombatManager.Instance.IsInProgress)
            {
                return -1;
            }

            if (base.IsCanonical)
            {
                return -1;
            }
            return MitigationTotal;
        }
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Mitigation", 10)
    ];
    
    public override Task BeforeCombatStart()
    {
        MitigationTotal = 0;
        return base.BeforeCombatStart();
    }
    
    public override decimal ModifyHpLostAfterOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        if (target != base.Owner.Creature)
        {
            return amount;
        }

        if (props.HasFlag(ValueProp.Unblockable))
        {
            return amount;
        }

        if (dealer == Owner.Creature)
        {
            return amount;
        }

        var reduce = Math.Min(base.DynamicVars["Mitigation"].BaseValue, amount);
        return Math.Max(0m, amount - reduce);
    }

    // 预览/结算会重复调用 ModifyHpLost，累计只能放这里（照滑溜），否则一次受击记两次
    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != base.Owner.Creature || result.Receiver != base.Owner.Creature) return Task.CompletedTask;
        if (!CombatManager.Instance.IsInProgress) return Task.CompletedTask;
        if (props.HasFlag(ValueProp.Unblockable)) return Task.CompletedTask;
        if (dealer == base.Owner.Creature) return Task.CompletedTask;

        var reduce = Math.Min(base.DynamicVars["Mitigation"].BaseValue, result.IntendedHpLoss);
        if (reduce <= 0) return Task.CompletedTask;

        Flash();
        MitigationTotal += (int)reduce;
        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != base.Owner.Creature.Side) return;
        if (!participants.Contains(base.Owner.Creature))
        {
            return;
        }
        if (MitigationTotal <= 0) return;
        if (MitigationTotal > 0)
        {
            Flash();
            await CreatureCmd.Damage(
                choiceContext,
                base.Owner.Creature,
                MitigationTotal,
                ValueProp.Unpowered,
                base.Owner.Creature,
                null,
                null);
            MitigationTotal = 0;
        }
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        MitigationTotal = 0;
        return Task.CompletedTask;
    }
}
