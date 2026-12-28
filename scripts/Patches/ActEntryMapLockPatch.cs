using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Runs;
using TouhouAncients.Scripts.CmdUtils;

namespace TouhouAncients.Scripts.Patches;

// 包裹 EnterAct 异步流程，防止 FadeIn 与 AfterActEntered 之间被点进起始节点
[HarmonyPatch(typeof(RunManager), nameof(RunManager.EnterAct))]
internal static class ActEntryMapLockEnterActPatch
{
    [HarmonyPrefix]
    private static void Prefix(out int __state) => __state = ActEntryPanelQueue.BeginActEntry();

    [HarmonyPostfix]
    private static void Postfix(ref Task __result, int __state)
        => __result = ActEntryPanelQueue.TrackActEntry(__result, __state);
}

[HarmonyPatch(typeof(NMapScreen), nameof(NMapScreen.SetTravelEnabled))]
internal static class ActEntryMapLockTravelPatch
{
    [HarmonyPrefix]
    private static void Prefix(ref bool enabled) => ActEntryPanelQueue.FilterSetTravelEnabled(ref enabled);
}

[HarmonyPatch(typeof(RunManager), nameof(RunManager.CleanUp))]
internal static class ActEntryMapLockCleanUpPatch
{
    [HarmonyPostfix]
    private static void Postfix() => ActEntryPanelQueue.Reset();
}
