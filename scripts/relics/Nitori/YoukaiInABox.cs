using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace TouhouAncients.Scripts.relics;

/// <summary>“箱中妖怪”</summary>
[Pool(typeof(EventRelicPool))]
public class YoukaiInABox : TouhouAncientRelics
{
    private const int DoubtCount = 1;
    private const int ChoiceCount = 3;
    private const int TargetEnergyCost = 3;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(DoubtCount),
        new DynamicVar("Choices", ChoiceCount),
        new DynamicVar("EnergyCost", TargetEnergyCost)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Doubt>(),
        .. HoverTipFactory.FromEnchantment<Slither>()
    ];

    public override bool CanAppear(Player? player)
    {
        return player != null && GetEligible3CostCards(player).Count > 0;
    }

    private static List<CardModel> GetEligible3CostCards(Player player)
    {
        var slither = ModelDb.Enchantment<Slither>();
        return player.Character.CardPool
            .GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint)
            .Where(c => !c.EnergyCost.CostsX && c.EnergyCost.GetWithModifiers(CostModifiers.None) == TargetEnergyCost && slither.CanEnchantCardType(c.Type))
            .OrderBy(c => c.Id.ToString(), StringComparer.Ordinal)
            .ToList();
    }

    public override async Task AfterObtained()
    {
        Flash();

        var doubt = Owner.RunState.CreateCard(ModelDb.Card<Doubt>(), Owner);
        var doubtResult = await CardPileCmd.Add(doubt, PileType.Deck);
        CardCmd.PreviewCardPileAdd(doubtResult, 2f);

        var pool = GetEligible3CostCards(Owner);
        if (pool.Count == 0) return;

        var picks = pool.UnstableShuffle(Owner.RunState.Rng.Niche).Take(ChoiceCount).ToList();
        var cards = new List<CardModel>(picks.Count);
        foreach (var canonical in picks)
        {
            var card = Owner.RunState.CreateCard(canonical, Owner);
            CardCmd.Enchant<Slither>(card, 1m);
            cards.Add(card);
        }

        CardModel? selected = await CardSelectCmd.FromChooseACardScreen(
            new BlockingPlayerChoiceContext(),
            cards,
            Owner,
            canSkip: false);

        if (selected != null)
        {
            var addResult = await CardPileCmd.Add(selected, PileType.Deck);
            CardCmd.PreviewCardPileAdd(addResult, 2f);
        }
    }
}
