using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Blitz;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;

namespace TouhouAncients.Scripts.Patches;

/// <summary>
/// 第一幕先古之民的最终抽取：涅奥 + 所有 BaseLib 注册且对本幕合法的自定义先古之民
/// （本 Mod 的 <see cref="TouhouAncientBase.ShowAct"/> == 1，其他 Mod 按自己的 <c>IsValidForAct</c>）
/// 平分概率。用 Postfix 覆盖抽签结果，而不是往候选里追加。
///
/// 为什么不依赖 BaseLib 自己的注入：≤3.4.5 的 <c>AddCustomAncientsToPool</c> 在第一幕
/// <c>_sharedAncientSubset == null</c> 时直接 return（第一幕永远只有涅奥），3.4.8+ 又会把同一批先古之民
/// 写进 <c>_sharedAncientSubset</c>（与本 Mod 旧的追加叠加 → 概率翻倍），版本间行为不一致。
/// 这里按同一份去重候选重抽一次，各版本结果相同，也不再依赖 IL 锚点（游戏更新不会让它静默失效）。
///
/// 随机流：用 <c>new Rng(RunState.Rng.Seed, act.Id.Entry)</c> 派生独立 RNG，不消耗原版 UpFront 序列，
/// 多人各端结果一致。
///
/// 极速 / 带 Modifier 的局只保留本 Mod 的一层先古之民（它们自己实现了那两条奖励分支），
/// 其他 Mod 的除非自己把结果写进了 <c>rooms.Ancient</c>（视为 opt-in），否则不参与。
/// </summary>
[HarmonyPatch]
internal static class Act1AncientPoolPatch
{
    /// <summary>
    /// 新版同时有 <c>GenerateRooms(RunState)</c>（转发）与 <c>GenerateRooms(Rng, UnlockState, bool, bool)</c>（真正干活），
    /// 只给方法名会抛 AmbiguousMatchException，所以按参数含 <see cref="UnlockState"/> 挑后者。
    /// </summary>
    private static MethodBase TargetMethod()
    {
        return AccessTools.GetDeclaredMethods(typeof(ActModel))
            .FirstOrDefault(m => m.Name == nameof(ActModel.GenerateRooms)
                                 && m.GetParameters().Any(p => p.ParameterType == typeof(UnlockState)))
            ?? throw new MissingMethodException(
                "[TouhouAncients] Act1AncientPoolPatch: 找不到 ActModel.GenerateRooms(Rng, UnlockState, ...)");
    }

    /// <summary>第一幕的 <c>_rooms</c>，用来写回抽签结果（<c>ActModel</c> 没有公开的 Ancient setter）。</summary>
    private static readonly FieldInfo? RoomsField = AccessTools.Field(typeof(ActModel), "_rooms");

    [HarmonyPostfix]
    private static void Postfix(ActModel __instance, UnlockState unlockState)
    {
        // 只接管第一幕；二/三幕仍由 BaseLib 往 _sharedAncientSubset 注入 + IsValidForAct 决定。
        if (__instance.Index != 0)
        {
            return;
        }

        if (RoomsField?.GetValue(__instance) is not RoomSet rooms)
        {
            return;
        }

        List<AncientEventModel> vanilla = __instance.GetUnlockedAncients(unlockState).ToList();
        if (vanilla.Count == 0)
        {
            // 原版候选为空 = 涅奥纪元未揭示，第一幕本来就没有先古之民，不要凭空造一个。
            return;
        }

        AncientEventModel? current = rooms.HasAncient ? rooms.Ancient : null;

        List<AncientEventModel> candidates = CollectAct1Ancients(__instance, vanilla, current);
        if (candidates.Count == 0)
        {
            // 全被禁用：保留原版结果（BanAncientPatch 可能已把它过滤成空）。
            return;
        }

        // 其他 Mod 用 ShouldForceSpawn 指定的先古之民优先，判据与 BaseLib 的 ForceAncientToSpawn 一致。
        if (current != null
            && ModelDb.AllSharedAncients.OfType<CustomAncientModel>()
                .Any(ancient => ancient.ShouldForceSpawn(__instance, current)))
        {
            return;
        }

        RunState? state = CurrentGeneratingRunState.State;
        if (state == null)
        {
            // 只有测试/调试会拿不到 RunState，此时维持原版结果。
            return;
        }

        AncientEventModel chosen = candidates.Count == 1
            ? candidates[0]
            : new Rng(state.Rng.Seed, __instance.Id.Entry).NextItem(candidates) ?? candidates[0];

        rooms.Ancient = chosen;
        Log.Info($"[TouhouAncients] Act1AncientPoolPatch: 第一幕候选 {candidates.Count} 位"
                 + $"（{string.Join(", ", candidates.Select(ancient => ancient.Id.Entry))}），抽中 {chosen.Id.Entry}");
    }

    /// <summary>
    /// 第一幕候选：原版解锁的先古之民（涅奥）+ 所有 BaseLib 注册且对本幕合法的自定义先古之民，按 Id 去重。
    /// </summary>
    private static List<AncientEventModel> CollectAct1Ancients(
        ActModel act, List<AncientEventModel> vanilla, AncientEventModel? current)
    {
        // 极速 / 带 Modifier 的局里涅奥是唯一发放对应奖励的入口，其他 Mod 的一层先古之民不参与；
        // 本 Mod 的一层先古之民自己实现了那两条分支，所以照常参与。
        bool restricted = IsNeowRewardRun(CurrentGeneratingRunState.State);

        List<AncientEventModel> result = new();
        HashSet<ModelId> seen = new();

        // 绕过 ActModel.GenerateRooms 的 IL 后 BanAncientPatch 的过滤不生效，涅奥的禁用开关要自己判。
        foreach (AncientEventModel ancient in vanilla)
        {
            if (TouhouAncientsConfig.IsBaseGameAncientBanned(ancient))
            {
                continue;
            }

            if (seen.Add(ancient.Id))
            {
                result.Add(ancient);
            }
        }

        // BaseLib 注册的自定义先古之民全在 AllSharedAncients 里（含本 Mod），其他库注册的亦然。
        foreach (CustomAncientModel ancient in ModelDb.AllSharedAncients.OfType<CustomAncientModel>())
        {
            if (restricted && ancient is not TouhouAncientBase)
            {
                continue;
            }

            // 幕数判定统一走 IsValidForAct：ShowAct == 1 的进第一幕，魔理沙等 ShowAct 2/3 在此返回 false。
            if (!ancient.IsValidForAct(act))
            {
                continue;
            }

            if (seen.Add(ancient.Id))
            {
                result.Add(ancient);
            }
        }

        // 其他 Mod 的 opt-in：受限局里 BaseLib 不往第一幕注入，此刻 rooms.Ancient 若是自定义先古之民，
        // 只可能是对方补丁自己写进去的——等于对方声明「我在这种局里也支持」，因此并入候选而不是排除。
        if (restricted
            && current != null
            && !vanilla.Any(ancient => ancient.Id == current.Id)
            && seen.Add(current.Id))
        {
            result.Add(current);
        }

        // 各端候选顺序必须一致（注册顺序取决于 mod 加载顺序，不保证稳定）。
        result.Sort((left, right) => string.Compare(left.Id.Entry, right.Id.Entry, StringComparison.Ordinal));
        return result;
    }

    /// <summary>极速局 / 带 Modifier 的局：涅奥是唯一发放对应奖励的入口。</summary>
    private static bool IsNeowRewardRun(RunState? state)
        => state != null && (state.Modifiers.Count > 0 || state.RunModels.OfType<BlitzRunModel>().Any());
}
