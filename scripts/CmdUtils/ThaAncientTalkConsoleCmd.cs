using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Events;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Saves;

namespace TouhouAncients.Scripts;

/// <summary>
/// thaantalk [scope] [index]：在当前先古之民事件房里重播一段对话。
/// 原版优先精确命中 VisitIndex，charVisits 固定时只会播同一条，重进房间也刷不出来。
/// </summary>
public sealed class ThaAncientTalkConsoleCmd : AbstractConsoleCmd
{
    public override string CmdName => "thaantalk";

    public override string Args => "[scope:string] [index:int]";

    public override string Description =>
        "Replays a random or indexed ancient dialogue in the current ancient event room " +
        "(scope: ANY / CHAR / character id).";

    /// <summary>纯本地表现，不碰存档与事件状态，无需同步。</summary>
    public override bool IsNetworked => false;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        if (NEventRoom.Instance is not { Layout: NAncientEventLayout layout } room)
            return new CmdResult(success: false, "Not in an ancient event room.");

        // NEventRoom 没有公开事件模型，只能读私有字段。
        if (Traverse.Create(room).Field("_event").GetValue<EventModel>() is not TouhouAncientBase ancient)
        {
            return new CmdResult(success: false, "Current event is not a TouhouAncients ancient.");
        }

        if (ancient.Owner is not { } owner)
        {
            return new CmdResult(success: false, "The ancient event has not been started yet.");
        }

        // 参数里数字是索引，其余是 scope；两者顺序随意。
        string? scope = null;
        int? index = null;
        foreach (var arg in args)
        {
            if (int.TryParse(arg, out var parsed))
            {
                index = parsed;
            }
            else
            {
                scope = arg;
            }
        }

        var set = ancient.DialogueSet;
        var charEntry = owner.Character.Id.Entry;
        var charDialogues = set.CharacterDialogues.TryGetValue(charEntry, out var list)
            ? list
            : Array.Empty<AncientDialogue>();

        var pool = ResolvePool(scope, set, charDialogues);
        if (pool == null)
        {
            return new CmdResult(success: false, $"Unknown dialogue scope '{scope}'.");
        }

        AncientDialogue? dialogue;
        if (index is { } wanted)
        {
            if (wanted < 0 || wanted >= pool.Count)
            {
                return new CmdResult(success: false,
                    $"Dialogue index {wanted} out of range (0..{Math.Max(pool.Count - 1, 0)}).");
            }

            dialogue = pool[wanted];
        }
        else
        {
            // 只有带重复标记的对话才会在后续访问里出现；一条都没有时退回整个 scope。
            var repeating = pool.Where(d => d.IsRepeating).ToList();
            var candidates = repeating.Count > 0 ? repeating : pool.ToList();

            // 排除当前正在播的那条，连按命令时才能看到不同台词。
            var currentKey = CurrentLineKey(layout);
            if (candidates.Count > 1 && currentKey != null)
            {
                candidates.RemoveAll(d => d.Lines.FirstOrDefault()?.LineText?.LocEntryKey == currentKey);
            }

            dialogue = Rng.Chaotic.NextItem(candidates);
        }

        if (dialogue == null || dialogue.Lines.Count == 0)
        {
            return new CmdResult(success: false, "No dialogue available.");
        }

        // 原版 SetupLayout 会给每行注入第一章名，重播时补上，否则 {Act1Name} 会原样显示。
        foreach (var line in dialogue.Lines)
        {
            line.LineText?.Add("Act1Name", owner.RunState.Acts[0].Title);
        }

        layout.ClearDialogue();
        layout.SetDialogue(dialogue.Lines);
        layout.OnSetupComplete();

        var visits = SaveManager.Instance.Progress.GetStatsForAncient(ancient.Id)?.GetVisitsAs(owner.Character.Id) ?? 0;
        return new CmdResult(success: true,
            $"Played {dialogue.Lines[0].LineText?.LocEntryKey} " +
            $"(charVisits {visits}, {pool.Count} in scope, {dialogue.Lines.Count} line(s))");
    }

    /// <summary>scope 省略时用 ANY；CHAR 是当前角色，也允许直接写角色 entry。</summary>
    private static IReadOnlyList<AncientDialogue>? ResolvePool(
        string? scope, AncientDialogueSet set, IReadOnlyList<AncientDialogue> charDialogues)
    {
        if (scope == null || scope.Equals("ANY", StringComparison.OrdinalIgnoreCase))
        {
            return set.AgnosticDialogues;
        }

        if (scope.Equals("CHAR", StringComparison.OrdinalIgnoreCase))
        {
            return charDialogues;
        }

        return set.CharacterDialogues.TryGetValue(scope, out var list) ? list : null;
    }

    /// <summary>当前正在播的对话首行本地化键；拿不到时返回 null。</summary>
    private static string? CurrentLineKey(NAncientEventLayout layout) =>
        Traverse.Create(layout).Field("_dialogue").GetValue<List<AncientDialogueLine>>()?
            .FirstOrDefault()?.LineText?.LocEntryKey;
}
