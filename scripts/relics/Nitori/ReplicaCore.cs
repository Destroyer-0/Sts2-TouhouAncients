using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;

namespace TouhouAncients.Scripts.relics;

/// <summary>仿制核心</summary>
[Pool(typeof(EventRelicPool))]
public class ReplicaCore : TouhouAncientRelics
{
    private const int RewardCount = 2;
    private const int OrbSlots = 2;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Rewards", RewardCount),
        new DynamicVar("OrbSlots", OrbSlots)
    ];

    public override async Task AfterObtained()
    {
        Flash();
        var options = new CardCreationOptions(
            [ModelDb.CardPool<DefectCardPool>()],
            CardCreationSource.Other,
            CardRarityOddsType.RegularEncounter);

        var rewards = new List<Reward>
        {
            new CardReward(options, 3, Owner),
            new CardReward(options, 3, Owner)
        };
        await RewardsCmd.OfferCustom(Owner, rewards);
    }

    public override async Task BeforeCombatStart()
    {
        Flash();
        await OrbCmd.AddSlots(Owner, OrbSlots);
    }
}
