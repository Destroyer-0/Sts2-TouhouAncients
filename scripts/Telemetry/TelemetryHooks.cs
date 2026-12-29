using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Debug;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Save;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Platform;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using TouhouAncients.Scripts.encounters;

namespace TouhouAncients.Scripts.Telemetry;

[HarmonyPatch]
internal static class TelemetryHooks
{
    private static TouhouTelemetry? _client;
    private static RunState? _active;
    private static int _restoredFloor;

    internal static void Initialize() => Safe(() =>
    {
        string directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            TouhouTelemetry.ModId, "Telemetry");
        string version = ModManager.Mods.FirstOrDefault(m => m.manifest?.id == TouhouTelemetry.ModId)
            ?.manifest?.version ?? "unknown";
        _client = new(directory, version, ReleaseInfoManager.Instance.ReleaseInfo?.Version ?? "unknown");
        SetConsent(TouhouAncientsConfig.EnableTelemetry);
        CombatManager.Instance.CombatWon += room => Safe(() => RecordVictory(room));
    });

    internal static void SetConsent(bool enabled)
    {
        if (!enabled) _active = null;
        _client?.SetConsent(enabled);
    }

    private static void Safe(Action work)
    {
        try { work(); }
        catch (Exception) { /* 遥测不得打断游戏回调。 */ }
    }

    private static BanSnapshot Snapshot()
    {
        var mask = TouhouAncientsConfig.BannedMask_Run ?? TouhouAncientsConfig.BuildBannedMask();
        var entries = TouhouAncientCmd.AllAncients()
            .Where(a => a is not IdleKoishiAncient)
            .Select(a => (Bit: TouhouAncientsConfig.GetBanBit(a.GetType()), Id: a.Id.Entry))
            .Where(a => a.Bit >= 0).ToArray();
        return new(entries.Select(a => a.Id).ToArray(),
            entries.Where(a => (mask & (1UL << a.Bit)) != 0).Select(a => a.Id).ToArray());
    }

    [HarmonyPostfix, HarmonyPatch(typeof(RunManager), nameof(RunManager.Launch))]
    private static void Launch(RunManager __instance, RunState __result) => Safe(() =>
    {
        _active = null;
        var mode = __instance.NetService.Type;
        if (_client?.Enabled != true || !__instance.ShouldSave ||
            mode is not (NetGameType.Singleplayer or NetGameType.Host or NetGameType.Client)) return;
        // 客机开局时间可能与房主存档不同。只在本地使用游戏已有的数值散列匹配续局。
        bool fresh = __result.TotalFloor == 0 && __result.VisitedMapCoords.Count == 0;
        _restoredFloor = fresh ? 0 : __result.TotalFloor;
        _ = _client.Start(__result.Rng.Seed, fresh, mode != NetGameType.Singleplayer,
            __result.AscensionLevel, __result.Players.Count, mode == NetGameType.Client ? null : Snapshot(),
            _restoredFloor);
        _active = __result;
    });

    [HarmonyPrefix, HarmonyPatch(typeof(RunManager), nameof(RunManager.CleanUp))]
    private static void Clear() => _active = null;

    [HarmonyPostfix, HarmonyPatch(typeof(AncientEventModel), "SetInitialEventState")]
    private static void Offered(AncientEventModel __instance, bool isPreFinished)
    {
        // 奖励页读档会重建底层事件，但没有重新展示选项。
        if (_active != null && !isPreFinished && __instance is TouhouAncientBase ancient)
            Safe(() => { if (_active.TotalFloor > _restoredFloor) Capture(ancient, null); });
    }

    // 各客户端都会执行所有人的选项；只取本机的最终结算，不监听可反复更改的投票。
    [HarmonyPrefix, HarmonyPatch(typeof(EventSynchronizer), "ChooseOptionForEvent")]
    private static void Chosen(EventSynchronizer __instance, Player player, int optionIndex)
    {
        if (_active == null) return;
        Safe(() =>
        {
            if (LocalContext.IsMe(player) && __instance.GetEventForPlayer(player) is TouhouAncientBase ancient
                && !ancient.IsFinished)
                Capture(ancient, ancient.CurrentOptions[optionIndex]);
        });
    }

    private static void Capture(TouhouAncientBase ancient, EventOption? selected)
    {
        if (_active == null || ancient.Owner?.RunState != _active || !LocalContext.IsMe(ancient.Owner)) return;
        static bool Leave(EventOption o) =>
            o.TextKey.EndsWith("." + GiveupTouhouAncientAndMeetNeow.LeaveDreamOptionName, StringComparison.Ordinal) ||
            o.TextKey.EndsWith("." + GiveupTouhouAncientAndMeetNeow.MeetNeowOptionName, StringComparison.Ordinal);
        static bool Fight(EventOption o) => o.TextKey.EndsWith(".fight", StringComparison.Ordinal);
        var options = ancient.CurrentOptions.Where(o => !o.IsLocked && !o.IsProceed).ToArray();
        if (selected != null && (!options.Contains(selected) || selected.WasChosen)) return;
        var relics = options.Select(o => o.Relic?.Id.Entry).OfType<string>().Distinct().ToArray();
        if (selected != null && relics.Length == 0 && !options.Any(Fight) && !options.Any(Leave)) return;
        string? choice = selected == null ? null : Fight(selected) ? "challenge" : Leave(selected) ? "leave" :
            selected.Relic != null ? "relic" : "other";
        var visit = new Visit(_active.CurrentActIndex + 1, _active.TotalFloor, ancient.Id.Entry,
            relics, options.Any(Fight) ? ancient.ChallengeEncounter?.Id.Entry : null,
            options.Any(Leave), choice, selected?.Relic?.Id.Entry);
        _ = _client!.Update(run => run.Record(visit));
    }

    private static void RecordVictory(CombatRoom room, string[]? rewards = null, string[]? claimed = null)
    {
        if (_active == null || room.CombatState.RunState != _active ||
            room.Encounter is not TouhouAncientEncounter encounter) return;
        int act = _active.CurrentActIndex + 1, floor = _active.TotalFloor;
        string id = encounter.Id.Entry;
        _ = _client!.Update(run => run.Victory(act, floor, id, rewards, claimed));
    }

    [HarmonyPostfix, HarmonyPatch(typeof(RewardsSetSynchronizer), nameof(RewardsSetSynchronizer.BeginRewardsSet))]
    private static void Rewards(RewardsSet set, Task __result)
    {
        if (_active == null) return;
        Safe(() =>
        {
            if (set.Room is not CombatRoom { Encounter: TouhouAncientEncounter } room ||
                !LocalContext.IsMe(set.Player) || !room.ExtraRewards.TryGetValue(set.Player, out var extra)) return;
            var relics = set.Rewards.OfType<RelicReward>().Where(r => extra.Contains(r) && r.Relic != null).ToArray();
            var offered = relics.Select(r => r.Relic!.Id.Entry).ToArray();
            RecordVictory(room, offered); // 读档回到奖励页时不会再触发 CombatWon。
            if (relics.Length > 0) _ = AfterRewards(__result, room, relics, offered);
        });
    }

    private static async Task AfterRewards(Task completed, CombatRoom room, RelicReward[] relics, string[] offered)
    {
        try
        {
            await completed;
            RecordVictory(room, offered, offered.Where((_, i) => relics[i].SuccessfullySelected).ToArray());
        }
        catch (Exception) { /* 未结算的奖励不作跳过处理。 */ }
    }

    private static Dictionary<(int Act, int Floor, string Encounter), int>? ReadChallengeDamage(SerializableRun save,
        ulong localId)
    {
        // RunHistory 的受伤数字属于整个地图节点。先古事件与挑战房共用这个节点。
        var damage = new Dictionary<(int Act, int Floor, string Encounter), int>();
        int floor = 0;
        for (int act = 0; act < save.MapPointHistory.Count; act++)
        {
            foreach (var point in save.MapPointHistory[act])
            {
                floor++;
                if (point.Rooms.LastOrDefault()?.ModelId is not { } id ||
                    ModelDb.GetByIdOrNull<AbstractModel>(id) is not TouhouAncientEncounter) continue;
                var player = point.PlayerStats.FirstOrDefault(p => p.PlayerId == localId);
                if (player != null) damage[(act + 1, floor, id.Entry)] = player.DamageTaken;
            }
        }
        return damage.Count > 0 ? damage : null;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(RunManager), nameof(RunManager.OnEnded))]
    private static void End(RunManager __instance, bool isVictory, PostRunProgressUpdateResult __result) => Safe(() =>
    {
        if (_active == null || __result.run is not { } save) return;
        var state = _active;
        _active = null;
        string? loss = !isVictory && state.CurrentRoom is CombatRoom
            { IsPreFinished: false, Encounter: TouhouAncientEncounter encounter } ? encounter.Id.Entry : null;
        if (TelemetryRunData.MeetsMinimum(save.RunTime)) Safe(() =>
        {
            if (LocalContext.NetId is { } localId && ReadChallengeDamage(save, localId) is { } damage)
                _ = _client!.Update(run => run.ApplyChallengeDamage(damage));
        });
        _ = _client!.Finish(state.Rng.Seed, save.RunTime, isVictory && save.CurrentActIndex >= 2,
            __instance.IsAbandoned, loss);
    });

    // 主菜单放弃不经过 RunManager.OnEnded；删档前先读盘结算。
    [HarmonyPrefix, HarmonyPatch(typeof(SaveManager), nameof(SaveManager.DeleteCurrentRun))]
    private static void AbandonSolo() => Safe(() =>
    {
        if (_active != null || _client?.Enabled != true) return;
        if (SaveManager.Instance.LoadRunSave() is not { Success: true, SaveData: { } save }) return;
        Abandoned(save, multiplayer: false, save.Players.FirstOrDefault()?.NetId);
    });

    [HarmonyPrefix, HarmonyPatch(typeof(SaveManager), nameof(SaveManager.DeleteCurrentMultiplayerRun))]
    private static void AbandonMultiplayer() => Safe(() =>
    {
        if (_active != null || _client?.Enabled != true) return;
        ulong localId = PlatformUtil.GetLocalPlayerId(PlatformUtil.PrimaryPlatform);
        if (SaveManager.Instance.LoadAndCanonicalizeMultiplayerRunSave(localId) is not
            { Success: true, SaveData: { } save }) return;
        Abandoned(save, multiplayer: true, localId);
    });

    private static void Abandoned(SerializableRun save, bool multiplayer, ulong? localId)
    {
        if (save.SerializableRng.Seed is not { } seed) return;
        var damage = localId is { } id ? ReadChallengeDamage(save, id) : null;
        // 主菜单放弃时进程已重启，本地记录只留在槽位文件里。
        _ = _client!.FinishSaved(new RunRngSet(seed).Seed, multiplayer, save.RunTime, cleared: false, abandoned: true,
            lostEncounter: null, damage);
    }
}
