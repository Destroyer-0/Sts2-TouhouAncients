using System;
using System.Collections.Generic;
using System.Linq;

namespace TouhouAncients.Scripts.Telemetry;

internal record TelemetryEvent(string Name, Dictionary<string, object> Properties);
internal record BanSnapshot(string[] Available, string[] Disabled);
internal record Visit(int Act, int Floor, string Ancient, string[] Offers, string? Challenge, bool CanLeave,
    string? Choice = null, string? Relic = null, bool Won = false,
    string[]? Rewards = null, string[]? Claimed = null, int? DamageTaken = null);

/// <summary>仅在本机暂存本人的选项；不写进游戏存档或联机同步包。</summary>
internal sealed class TelemetryRunData(ulong localKey, int ascension, int players, BanSnapshot? bans)
{
    internal const int MinimumSeconds = 300;
    // 调试/统计排查时可关掉门槛。
    internal static bool EnforceMinimumSeconds = false;
    internal static bool MeetsMinimum(long seconds) => !EnforceMinimumSeconds || seconds >= MinimumSeconds;
    public ulong LocalKey { get; init; } = localKey;
    public int Ascension { get; init; } = ascension;
    public int Players { get; init; } = players;
    public BanSnapshot? Bans { get; init; } = bans;
    public List<Visit> Visits { get; init; } = [];

    public void Record(Visit visit)
    {
        // 重新进入未完成的事件时以本次实际选择为准。
        Visits.RemoveAll(v => v.Act == visit.Act && v.Floor == visit.Floor);
        Visits.Add(visit);
    }

    public void Victory(int act, int floor, string encounter, string[]? rewards = null, string[]? claimed = null)
    {
        int i = Visits.FindLastIndex(v => v.Act == act && v.Floor == floor &&
            v.Choice == "challenge" && v.Challenge == encounter);
        if (i < 0) return;
        var v = Visits[i];
        Visits[i] = rewards == null ? v with { Won = true } :
            v with { Won = true, Rewards = rewards, Claimed = claimed };
    }

    public void ApplyChallengeDamage(IReadOnlyDictionary<(int Act, int Floor, string Encounter), int> damage)
    {
        for (int i = 0; i < Visits.Count; i++)
        {
            var v = Visits[i];
            if (v.Choice != "challenge" || v.Challenge == null) continue;
            Visits[i] = v with { DamageTaken = damage.TryGetValue((v.Act, v.Floor, v.Challenge), out int value)
                && value >= 0 ? value : null };
        }
    }

    public List<TelemetryEvent> Finish(long seconds, bool cleared, bool abandoned, string? lostEncounter)
    {
        List<TelemetryEvent> events = [];
        if (!MeetsMinimum(seconds)) return events;
        string runId = Guid.NewGuid().ToString("D");
        Dictionary<string, object> Add(string name, Visit? visit = null)
        {
            Dictionary<string, object> p = new()
            {
                ["run_id"] = runId, ["ascension"] = Ascension, ["player_count"] = Players,
                ["cleared_act3"] = cleared
            };
            if (visit != null)
            {
                p["act"] = visit.Act;
                p["ancient_id"] = visit.Ancient;
            }
            events.Add(new(name, p));
            return p;
        }

        if (Bans != null)
        {
            var config = Add("ancient_config");
            config["available_ancients"] = Bans.Available;
            config["disabled_ancients"] = Bans.Disabled;
        }
        foreach (var v in Visits)
        {
            var choice = Add("ancient_choice", v);
            choice["offered_relics"] = v.Offers;
            choice["can_challenge"] = v.Challenge != null;
            choice["can_leave"] = v.CanLeave;
            choice["result"] = v.Choice ?? "unresolved";
            if (v.Relic != null) choice["relic_id"] = v.Relic;
            if (v.Choice != "challenge" || v.Challenge == null) continue;
            // 战败时 OnEnded 可能先于 CombatEnded；退出奖励页时不能把未领取误判成跳过。
            if (!v.Won && (v != Visits[^1] || v.Challenge != lostEncounter)) continue;
            var result = Add("challenge_result", v);
            result["challenge_id"] = v.Challenge;
            result["result"] = v.Won ? "win" : "loss";
            if (v.DamageTaken is int damage) result["damage_taken"] = damage;
            if (!v.Won || v.Rewards == null || v.Claimed == null) continue;
            var rewards = Add("challenge_rewards", v);
            rewards["challenge_id"] = v.Challenge;
            rewards["offered_relics"] = v.Rewards;
            rewards["claimed_relics"] = v.Claimed;
        }
        var finish = Add("run_finished");
        finish["ancient_ids"] = Visits.Select(v => v.Ancient).Distinct().ToArray();
        finish["result"] = abandoned ? "abandoned" : cleared ? "win" : "loss";
        return events;
    }
}
