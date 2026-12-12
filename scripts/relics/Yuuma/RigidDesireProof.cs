using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 刚欲之证：每回合获得1能量。你不能连续打出TypeLimit张同类型牌。
/// 通过 ShouldPlay 重写实现。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class RigidDesireProof : TouhouAncientRelics
{
    public override string DefaultFileName => "yuuma_default";
    

    public override bool HasUponPickupEffect => false;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(1),
        new DynamicVar("TypeLimit", 3),
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.ForEnergy(this),
    ];

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        if (player != base.Owner) return amount;
        return amount + DynamicVars.Energy.IntValue;
    }

    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType)
    {
        if (card.Owner != base.Owner) return true;
        if (autoPlayType != AutoPlayType.None) return true;

        int needed = DynamicVars["TypeLimit"].IntValue - 1;
        if (needed <= 0) return false;

        Creature? ownerCreature = Owner.Creature;
        ICombatState? combatState = ownerCreature?.CombatState;
        if (ownerCreature == null || combatState == null) return true;

        if (CombatManager.Instance.History.Entries is IReadOnlyList<CombatHistoryEntry> entries)
        {
            int streak = 0;
            // 历史按时间追加，本回合条目连续位于尾部，跨回合即停
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                CombatHistoryEntry entry = entries[i];
                if (!entry.HappenedThisTurn(combatState)) break;
                if (entry is not CardPlayStartedEntry started || started.Actor != ownerCreature) continue;
                if (started.CardPlay.Card.Type != card.Type) return true;
                if (++streak >= needed) return false;
            }

            return true;
        }

        int fallbackStreak = 0;
        foreach (CombatHistoryEntry entry in CombatManager.Instance.History.Entries)
        {
            if (entry is not CardPlayStartedEntry started ||
                started.Actor != ownerCreature ||
                !started.HappenedThisTurn(combatState))
            {
                continue;
            }

            fallbackStreak = started.CardPlay.Card.Type == card.Type ? fallbackStreak + 1 : 0;
        }

        return fallbackStreak < needed;
    }
}
