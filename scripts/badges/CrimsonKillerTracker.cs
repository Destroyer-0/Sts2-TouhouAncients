using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using TouhouAncients.Scripts.cards;

namespace TouhouAncients.Scripts.badges;

/// <summary>统计梦想封印击杀的敌人数，达到 20 解锁徽章。</summary>
public class CrimsonKillerTracker : BadgeModel
{
    public override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented || !creature.IsEnemy) return Task.CompletedTask;
        if (source is not DreamSeal dreamSeal || !LocalContext.IsMine(dreamSeal)) return Task.CompletedTask;
        if (dreamSeal.Owner is not { } player) return Task.CompletedTask;

        CrimsonKiller.AddKill(player);
        return Task.CompletedTask;
    }
}
