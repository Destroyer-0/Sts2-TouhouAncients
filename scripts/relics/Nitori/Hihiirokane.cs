using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace TouhouAncients.Scripts.relics;

/// <summary>绯绯色金</summary>
[Pool(typeof(EventRelicPool))]
public class Hihiirokane : TouhouAncientRelics
{
    public const int GoldAmount = 60;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GoldVar(GoldAmount)
    ];
}

[HarmonyPatch(typeof(RelicCmd), nameof(RelicCmd.Obtain),
    new[] { typeof(RelicModel), typeof(Player), typeof(int) })]
public static class HihiirokaneObtainPatch
{
    [HarmonyPostfix]
    private static void AfterObtain(RelicModel relic, Player player, ref Task<RelicModel> __result)
    {
        var hihiirokane = player.GetRelic<Hihiirokane>();
        if (hihiirokane == null || relic == hihiirokane) return;
        if (player.RunState.CurrentRoom is MerchantRoom) return;

        __result = GrantGoldAfterObtain(__result, hihiirokane, player);
    }

    private static async Task<RelicModel> GrantGoldAfterObtain(Task<RelicModel> original, Hihiirokane hihiirokane, Player player)
    {
        var obtained = await original;
        hihiirokane.Flash();
        await PlayerCmd.GainGold(Hihiirokane.GoldAmount, player);
        return obtained;
    }
}
