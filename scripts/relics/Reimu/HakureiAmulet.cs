using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using TouhouAncients.Scripts.powers;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 博丽灵札：每场战斗开始时所有敌人失去 2 点力量；
/// 每场战斗中阻止每个敌人第一次尝试获得的力量。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class HakureiAmulet : TouhouAncientRelics
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("StrengthLoss", 2m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>()];

    private HashSet<PowerModel> trackedLossPowers = new();
    private HashSet<Creature> restorePending = new();

    // MemberwiseClone 会共享引用字段，必须重建
    protected override void AfterCloned()
    {
        base.AfterCloned();
        trackedLossPowers = new HashSet<PowerModel>();
        restorePending = new HashSet<Creature>();
    }

    public override async Task BeforeCombatStart()
    {
        trackedLossPowers.Clear();
        restorePending.Clear();

        Creature? self = base.Owner?.Creature;
        if (self?.CombatState == null) return;

        Flash();
        foreach (Creature enemy in self.CombatState.GetOpponentsOf(self).Where(c => c.IsAlive))
        {
            await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), enemy,
                -base.DynamicVars["StrengthLoss"].BaseValue, self, null);
        }
    }

    /// <summary>
    /// 第一次力量尝试前在敌人身上挂标记；之后由 TryModifyPowerAmountReceived 消耗它完成阻止。
    /// </summary>
    public override async Task BeforePowerAmountChanged(PowerModel power, decimal amount, Creature target,
        Creature? applier, CardModel? cardSource)
    {
        if (!target.IsEnemy || !target.IsAlive) return;

        if (IsTemporaryStrengthLoss(power))
        {
            TrackTemporaryStrengthLoss(power, target);
            // 减层时临时减力 Power 会立刻回补力量，同样算恢复
            if (amount < 0m) restorePending.Add(target);
            return;
        }

        if (amount <= 0m) return;
        if (!IsStrengthGain(power)) return;
        if (base.Owner?.Creature == null) return;
        if (restorePending.Contains(target)) return;
        if (target.GetPower<HakureiAmuletMarkPower>() != null) return;

        await PowerCmd.Apply<HakureiAmuletMarkPower>(
            new ThrowingPlayerChoiceContext(), target, 1m, base.Owner.Creature, null, silent: true);
    }

    public override bool TryModifyPowerAmountReceived(PowerModel canonicalPower, Creature target, decimal amount,
        Creature? applier, out decimal modifiedAmount)
    {
        modifiedAmount = amount;
        if (amount <= 0m) return false;
        if (!IsStrengthGain(canonicalPower)) return false;
        if (!target.IsEnemy) return false;

        // 临时失去力量结束时的恢复，不算获得，也不消耗每场一次的阻止机会
        if (restorePending.Remove(target)) return false;

        HakureiAmuletMarkPower? mark = target.GetPower<HakureiAmuletMarkPower>();
        if (mark == null || mark.Consumed) return false;

        // 只消耗一次：多个持有者的后续 listener 看到 Consumed 后放行
        mark.Consume();
        Flash();
        modifiedAmount = 0m;
        return true;
    }

    // 兜底清理：改用非正常移除（如 PlowPower）没走到恢复时，别把标记留到下回合
    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        foreach (Creature creature in participants) restorePending.Remove(creature);
        return Task.CompletedTask;
    }

    // 临时减力 Power 的真实移除点，无法从 Apply 参数区分恢复与敌人自 buff
    private void TrackTemporaryStrengthLoss(PowerModel power, Creature target)
    {
        if (!trackedLossPowers.Add(power)) return;

        void OnRemoved()
        {
            power.Removed -= OnRemoved;
            trackedLossPowers.Remove(power);
            restorePending.Add(target);
        }

        power.Removed += OnRemoved;
    }

    // 临时力量整条阻止（含回合结束的扣除），所以连临时力量 Power 一起拦；
    // mod 的临时力量继承 ITemporaryPower，不一定是原版 TemporaryStrengthPower
    private static bool IsStrengthGain(PowerModel power) =>
        power is StrengthPower ||
        (power is ITemporaryPower temporary && power.Type == PowerType.Buff &&
         temporary.InternallyAppliedPower is StrengthPower);

    private static bool IsTemporaryStrengthLoss(PowerModel power) =>
        power is ITemporaryPower temporary && power.Type == PowerType.Debuff &&
        temporary.InternallyAppliedPower is StrengthPower;
}