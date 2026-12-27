using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace TouhouAncients.Scripts.relics;

/// <summary>3D打印机</summary>
[Pool(typeof(EventRelicPool))]
public class ThreeDPrinter : TouhouAncientRelics
{
    private const int RewardCount = 3;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Rewards", RewardCount)
    ];

    public override async Task AfterObtained()
    {
        Flash();
        var options = CardCreationOptions.ForRoom(Owner, RoomType.Monster);
        var generated = CardFactory.CreateForReward(Owner, 3, options)
            .Select(r => r.Card)
            .ToList();

        var rewards = new List<Reward>(RewardCount)
        {
            new CardReward(generated, CardCreationSource.Other, Owner, options)
        };
        for (int i = 1; i < RewardCount; i++)
        {
            var copy = generated.Select(c => Owner.RunState.CloneCard(c)).ToList();
            rewards.Add(new CardReward(copy, CardCreationSource.Other, Owner, options));
        }
        await RewardsCmd.OfferCustom(Owner, rewards);
    }
}
