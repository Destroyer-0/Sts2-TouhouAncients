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

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 天启万象：
/// 在你的第三回合开始时，将你当前的正面状态再获得一遍。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class HeavenlyRevelation : TouhouAncientRelics
{
    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != base.Owner.Creature.Side) return;
        
        if (!participants.Contains(Owner.Creature))
        {
            return ;
        }
        
        if (CombatManager.Instance.PlayersTakingExtraTurn.Count > 0) return; // 额外回合跳过
        if (combatState.RoundNumber != 3) return;

        Flash();

        var creature = base.Owner.Creature;
        // 先快照：重获 Instanced 类状态会往 Powers 里加新实例
        var buffs = creature.Powers
            .Where(p => p.Type == PowerType.Buff && p.Amount > 0)
            .Select(p => (p.Id, p.Amount, p.Applier))
            .ToList();

        await PlayerCmd.GainStars(Owner.PlayerCombatState.Stars, Owner);
        foreach (var (id, amount, applier) in buffs)
        {
            var model = ModelDb.GetByIdOrNull<PowerModel>(id);
            if (model == null) continue;

            // 走标准获得流程（而非直接改层数），Instanced 类会得到独立新实例
            await PowerCmd.Apply(new ThrowingPlayerChoiceContext(), model.ToMutable(amount), creature, amount, applier, null);
        }
    }
}
