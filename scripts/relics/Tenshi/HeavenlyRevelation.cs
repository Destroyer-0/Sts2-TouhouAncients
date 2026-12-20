using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
            .Where(p => p.TypeForCurrentAmount == PowerType.Buff && p.StackType == PowerStackType.Counter && p.Amount > 0)
            .ToList();

        await PlayerCmd.GainStars(Owner.PlayerCombatState.Stars, Owner);

        var ctx = new ThrowingPlayerChoiceContext();
        foreach (var buff in buffs)
        {
            var applier = buff.Applier ?? Owner.Creature;

            // 共享实例直接叠加层数；ToMutable 的克隆 Owner 为 null，Apply 时会 NRE
            if (buff.InstanceType == PowerInstanceType.None)
            {
                await PowerCmd.Apply(ctx, buff, creature, buff.Amount, applier, null);
                continue;
            }

            // Instanced 类需要独立新实例，走标准获得流程
            if (buff.ClonePreservingMutability() is not PowerModel clone) continue;
            CopyInternalData(buff, clone);
            await PowerCmd.Apply(ctx, clone, creature, buff.Amount, applier, null);
        }
    }

    // 克隆时 _internalData 会被重置为 InitInternalData() 的新实例，需拷回原数据
    private void CopyInternalData(PowerModel source, PowerModel target)
    {
        var field = typeof(PowerModel).GetField("_internalData", BindingFlags.Instance | BindingFlags.NonPublic);
        if (field?.GetValue(source) is not { } data) return;

        var dataClone = Activator.CreateInstance(data.GetType(), nonPublic: true);
        foreach (var f in data.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            f.SetValue(dataClone, f.GetValue(data));
        field.SetValue(target, dataClone);
    }
}
