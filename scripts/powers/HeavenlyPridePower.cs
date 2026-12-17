using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.monsters;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 天骄之傲：比那名居天子的核心能力。
/// - 受到未被格挡的攻击伤害时，获得 1 层覆甲；
/// - 回合结束（敌人侧回合结束）时若本回合未受到未被格挡的攻击伤害，累计计数 +1；
/// - 累计达到 Amount（固定 3）时，失去所有覆甲并强制下一次意图变为无念无想，随后计数清零。
/// DisplayAmount = 距离触发还剩的回合数（Amount - 内部计数）；{Amount} 恒为 3。
/// </summary>
public sealed class HeavenlyPridePower : TouhouAncientPowerModel
{
    private const int ArmorAmount = 1;

    private int _turnsWithoutUnblockedDamage;
    private bool _tookUnblockedAttackDamageThisRound;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("ArmorAmount", ArmorAmount)];

    public override int DisplayAmount => base.Amount - _turnsWithoutUnblockedDamage;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromPowerWithPowerHoverTips<PlatingPower>();

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != base.Owner) return;
        if (result.UnblockedDamage <= 0) return;
        // 仅统计攻击伤害（被格挡的伤害 UnblockedDamage 为 0，视为未受攻击伤害）
        if (!props.IsPoweredAttack()) return;

        _tookUnblockedAttackDamageThisRound = true;
        Flash();
        await PowerCmd.Apply<PlatingPower>(new ThrowingPlayerChoiceContext(), base.Owner,
            base.DynamicVars["ArmorAmount"].BaseValue, base.Owner, null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy) return;
        if (!participants.Contains(base.Owner)) return;
        if (base.Owner.IsDead) return;

        bool tookDamage = _tookUnblockedAttackDamageThisRound;
        _tookUnblockedAttackDamageThisRound = false;

        if (tookDamage) return;

        _turnsWithoutUnblockedDamage++;
        InvokeDisplayAmountChanged();

        if (_turnsWithoutUnblockedDamage < base.Amount) return;

        await TriggerMusouMusou();
    }

    private async Task TriggerMusouMusou()
    {
        Flash();
        // 失去所有覆甲
        await PowerCmd.Remove<PlatingPower>(base.Owner);

        // 下一次意图变为无念无想
        if (base.Owner.Monster is HinanawiTenshiMonster tenshi)
        {
            tenshi.EnterMusouMusou();
        }

        ResetTurnsWithoutDamage();
    }

    /// <summary>计数重置（天骄之傲触发后、全人类的绯想天结束后调用）。</summary>
    public void ResetTurnsWithoutDamage()
    {
        _turnsWithoutUnblockedDamage = 0;
        _tookUnblockedAttackDamageThisRound = false;
        InvokeDisplayAmountChanged();
    }
}
