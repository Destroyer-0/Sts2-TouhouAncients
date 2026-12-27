using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace TouhouAncients.Scripts.relics;

/// <summary>帆布荷包</summary>
[Pool(typeof(EventRelicPool))]
public class CanvasPouch : TouhouAncientRelics
{
    protected override bool BlockedInBlitz => true;

    private bool _used;

    [SavedProperty]
    public bool TouhouAncients_Used
    {
        get => _used;
        set
        {
            AssertMutable();
            _used = value;
            Status = value ? RelicStatus.Disabled : RelicStatus.Normal;
        }
    }

    public override decimal ModifyMerchantPrice(Player player, MerchantEntry entry, decimal originalPrice)
    {
        if (player != Owner || TouhouAncients_Used) return originalPrice;
        if (entry is MerchantRelicEntry relicEntry && relicEntry.Model?.Rarity == RelicRarity.Shop)
        {
            return 0m;
        }
        return originalPrice;
    }

    public override Task AfterItemPurchased(Player player, MerchantEntry itemPurchased, int goldSpent)
    {
        if (player != Owner || TouhouAncients_Used) return Task.CompletedTask;
        if (itemPurchased is MerchantRelicEntry relicEntry && relicEntry.Model?.Rarity == RelicRarity.Shop)
        {
            TouhouAncients_Used = true;
            Flash();
        }
        return Task.CompletedTask;
    }
}

[HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.CreateForNormalMerchant))]
public static class CanvasPouchMerchantPatch
{
    [HarmonyPostfix]
    private static void AfterCreateForNormalMerchant(Player player, MerchantInventory __result)
    {
        var pouch = player.GetRelic<CanvasPouch>();
        if (pouch == null || pouch.TouhouAncients_Used) return;
        if (__result.RelicEntries.Count < 2) return;

        var fillRelic = AccessTools.Method(
            typeof(MerchantRelicEntry),
            "FillSlot",
            new[] { typeof(RelicRarity), typeof(IEnumerable<RelicModel>) });
        if (fillRelic == null) return;

        var blacklist = __result.RelicEntries
            .Where((_, idx) => idx != 1)
            .Select(e => e.Model?.CanonicalInstance)
            .OfType<RelicModel>()
            .ToHashSet();

        fillRelic.Invoke(__result.RelicEntries[1], new object[] { RelicRarity.Shop, blacklist });
        __result.RelicEntries[1].CalcCost();
    }
}
