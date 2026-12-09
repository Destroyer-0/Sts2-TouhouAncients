using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Badges;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Runs;
using TouhouAncients.Scripts.cards;

namespace TouhouAncients.Scripts.badges;

/// <summary>结算时牌组里仍有至少 3 张完美底片。已登报的底片留在牌组里也计入；打空被移除的自然不算。</summary>
public class WarCorrespondent : TouhouAncientBadge
{
    private const int RequiredPerfectFilms = 3;

    public WarCorrespondent() : base(requiresWin: false, multiplayerOnly: false)
    {
    }

    public override BadgeRarity Rarity(SerializableRun run, SerializablePlayer player) => BadgeRarity.Gold;

    public override bool IsObtained(SerializableRun run, SerializablePlayer player)
    {
        ModelId filmId = ModelDb.Card<PhotoFilm>().Id;
        return player.Deck.Count(card => card.Id == filmId && IsPerfect(card)) >= RequiredPerfectFilms;
    }

    /// <summary>读卡牌 [SavedProperty]，键名即 C# 属性名。</summary>
    private static bool IsPerfect(SerializableCard card) =>
        card.Props?.bools?.Any(saved => saved.name == nameof(PhotoFilm.PhotoFilm_IsPerfect) && saved.value) == true;
}
