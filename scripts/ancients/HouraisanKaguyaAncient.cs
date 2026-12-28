using Godot;
using MegaCrit.Sts2.Core.Entities.Ancients;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using TouhouAncients.Scripts.encounters;
using TouhouAncients.Scripts.relics;

namespace TouhouAncients.Scripts;

public class HouraisanKaguyaAncient : TouhouAncientBase
{
    public override int? ShowAct => 3;
    public override Color ButtonColor => new(0.1f, 0.1f, 0.1f, 0.7f);
    public override Color DialogueColor => new(0.9f, 0.3f, 0.5f, 1f);

    public override string? CustomMapIconPath => "res://images/icon/MapNode/HouraisanKaguya_MapNode.png";
    public override string? CustomMapIconOutlinePath => "res://images/icon/MapNode/Outline/HouraisanKaguya_MapNode.png";
    public override string? CustomRunHistoryIconPath => "res://images/icon/Character/HouraisanKaguya.png";
    public override string? CustomRunHistoryIconOutlinePath => "res://images/icon/Character/Outline/HouraisanKaguya.png";

    public override TouhouAncientEncounter? ChallengeEncounter => ModelDb.Encounter<HouraisanKaguyaEncounter>();

    // 游戏先查 ANY 通用池再进重复池；把妹红拉黑才能彻底不触发通用对话
    public override IEnumerable<CharacterModel> AnyCharacterDialogueBlacklist =>
        base.Owner?.Character is { } character
        && character.Id.Entry.Contains("MOKOU", StringComparison.OrdinalIgnoreCase)
            ? new[] { character }
            : Array.Empty<CharacterModel>();

    protected override AncientDialogueSet DefineDialogues()
    {
        var dialogs = base.DefineDialogues();
        var mokouKeys = dialogs.CharacterDialogues.Keys
            .Where(k => k.Contains("MOKOU", StringComparison.OrdinalIgnoreCase))
            .ToList();
        foreach (var key in mokouKeys)
        {
            // 前 6 次按 0→1→2→3→4→5 固定，之后只循环 r 后缀的可重复对话
            dialogs.CharacterDialogues[key] = dialogs.CharacterDialogues[key]
                .Select((d, i) => new AncientDialogue(Enumerable.Repeat("", d.Lines.Count).ToArray())
                {
                    VisitIndex = i
                })
                .ToList();
        }
        return dialogs;
    }
    
    protected override IReadOnlyList<TARelicOptionGroup> TARelicOptionPools =>
    [
        (CreateTARelicOptionPool(
            TARelicOption<RyukeiNoTama>(),
            TARelicOption<HinezumiNoKawagoromo>(),
            TARelicOption<TsubameNoKoyasugai>(),
            TARelicOption<HotokeMishiIshiNoHachi>(),
            TARelicOption<HouraiNoTamae>()
        ), 2),
        CreateTARelicOptionPool(
            TARelicOption<KonshiiNoKusuri>(),
            TARelicOption<EienteiZakushi>(),
            TARelicOption<KaguyaSecretTreasure>()
        )
    ];
}
