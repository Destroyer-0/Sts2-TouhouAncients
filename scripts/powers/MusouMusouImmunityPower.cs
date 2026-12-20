using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 无念无想：比那名居天子的 1 回合免疫。
/// 免疫易伤、虚弱、脆弱以及所有伤害；持续到下一个敌人侧回合开始时移除。
/// </summary>
public sealed class MusouMusouImmunityPower : TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>阻挡易伤、虚弱、脆弱挂到持有者身上。</summary>
    public override bool TryModifyPowerAmountReceived(PowerModel canonicalPower, Creature target,
        decimal amount, Creature? applier, out decimal modifiedAmount)
    {
        if (target == base.Owner &&
            canonicalPower is VulnerablePower or WeakPower or FrailPower)
        {
            modifiedAmount = 0m;
            return true;
        }

        modifiedAmount = amount;
        return false;
    }

    /// <summary>所有伤害上限归零（攻击伤害不造成伤害/不消耗格挡）。</summary>
    public override decimal ModifyDamageCap(Creature? target, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (target != base.Owner) return decimal.MaxValue;
        if (!CombatManager.Instance.IsInProgress) return decimal.MaxValue;
        return 0m;
    }

    /// <summary>兜底：持有者失去的生命值归零。</summary>
    public override decimal ModifyHpLostAfterOsty(Creature target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        if (timing != DamagePreviewTiming.None) return amount;
        if (target != base.Owner) return amount;
        if (!CombatManager.Instance.IsInProgress) return amount;
        return 0m;
    }

    public override Task AfterModifyingDamageAmount(CardModel? cardSource)
    {
        Flash();
        return Task.CompletedTask;
    }

    /// <summary>下一个敌人侧回合开始时移除（覆盖完整的一个玩家回合）。</summary>
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != CombatSide.Enemy) return;
        if (!participants.Contains(base.Owner)) return;

        Flash();
        await PowerCmd.Decrement(this);
    }
}
