using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace TouhouAncients.Scripts.relics;

/// <summary>铜制零件</summary>
[Pool(typeof(EventRelicPool))]
public class CopperParts : TouhouAncientRelics
{
    private const int GoldThreshold = 80;

    protected override bool BlockedInBlitz => true;

    private int _goldProgress;

    public override bool ShowCounter => true;
    public override int DisplayAmount => _goldProgress;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GoldVar(GoldThreshold)
    ];

    [SavedProperty]
    public int TouhouAncients_GoldProgress
    {
        get => _goldProgress;
        set
        {
            AssertMutable();
            _goldProgress = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override Task AfterItemPurchased(Player player, MerchantEntry itemPurchased, int goldSpent)
    {
        if (player != Owner || goldSpent <= 0) return Task.CompletedTask;

        int progress = TouhouAncients_GoldProgress + goldSpent;
        var upgraded = new List<CardModel>();

        while (progress >= GoldThreshold)
        {
            progress -= GoldThreshold;
            var candidates = PileType.Deck.GetPile(Owner).Cards
                .Where(c => c.IsUpgradable)
                .ToList();
            if (candidates.Count == 0) continue;

            var pick = Owner.RunState.Rng.Niche.NextItem(candidates);
            if (pick != null)
            {
                CardCmd.Upgrade(pick);
                upgraded.Add(pick);
            }
        }

        TouhouAncients_GoldProgress = progress;

        if (upgraded.Count > 0)
        {
            Flash();
            CardCmd.Preview(upgraded);
        }

        return Task.CompletedTask;
    }
}
