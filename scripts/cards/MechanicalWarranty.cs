using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace TouhouAncients.Scripts.cards;

/// <summary>机械保修</summary>
[Pool(typeof(CurseCardPool))]
public class MechanicalWarranty : TouhouAncientCards
{
    public override string? Author => "すばち";
    private const int GoldLossPerTurn = 10;
    public const int GoldSpentThreshold = 300;

    private int _goldSpent;

    public override int MaxUpgradeLevel => 0;
    public override bool HasTurnEndInHandEffect => true;

    public override bool UseAncientFrame => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GoldVar(GoldLossPerTurn),
        new DynamicVar("GoldSpent", GoldSpentThreshold),
        new DynamicVar("GoldThreshold", GoldSpentThreshold)
    ];

    [SavedProperty]
    public int TouhouAncients_GoldSpent
    {
        get => _goldSpent;
        set
        {
            AssertMutable();
            _goldSpent = value;
            DynamicVars["GoldSpent"].BaseValue = Math.Max(0, GoldSpentThreshold - value);
        }
    }

    public MechanicalWarranty() : base(1, CardType.Curse, CardRarity.Curse, TargetType.None, shouldShowInCardLibrary: true)
    {
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        return Task.CompletedTask;
    }

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        await PlayerCmd.LoseGold(GoldLossPerTurn, Owner, GoldLossType.Lost);
    }

    protected override void AddExtraArgsToDescription(MegaCrit.Sts2.Core.Localization.LocString description)
    {
        bool showProgress = !IsCanonical && Pile != null;
        int spent = DeckVersion is MechanicalWarranty deckCard ? deckCard.TouhouAncients_GoldSpent : TouhouAncients_GoldSpent;
        description.Add("ShowProgress", showProgress);
        description.Add("GoldSpent", Math.Max(0, GoldSpentThreshold - spent));
        description.Add("GoldThreshold", GoldSpentThreshold);
    }
}

[HarmonyPatch(typeof(PlayerCmd), nameof(PlayerCmd.LoseGold))]
public static class MechanicalWarrantyGoldPatch
{
    [HarmonyPrefix]
    private static void CaptureOldGold(Player player, out int __state)
    {
        __state = player.Gold;
    }

    [HarmonyPostfix]
    private static void AfterLoseGold(decimal amount, Player player, GoldLossType goldLossType, int __state, ref Task __result)
    {
        if (amount <= 0m || goldLossType == GoldLossType.Stolen) return;
        int spent = Math.Max(0, __state - player.Gold);
        if (spent <= 0) return;

        var warranties = PileType.Deck.GetPile(player).Cards.OfType<MechanicalWarranty>().ToList();
        if (warranties.Count == 0) return;

        __result = ProcessGoldSpentAsync(__result, player, warranties, spent);
    }

    private static async Task ProcessGoldSpentAsync(Task original, Player player, List<MechanicalWarranty> warranties, int spent)
    {
        await original;
        var toRemove = new List<MechanicalWarranty>();
        foreach (var card in warranties)
        {
            card.TouhouAncients_GoldSpent += spent;
            if (card.TouhouAncients_GoldSpent >= MechanicalWarranty.GoldSpentThreshold)
            {
                toRemove.Add(card);
            }
        }

        if (player.PlayerCombatState != null)
        {
            foreach (var combatCard in player.PlayerCombatState.AllCards.OfType<MechanicalWarranty>().ToList())
            {
                if (combatCard.DeckVersion is MechanicalWarranty deckCard)
                {
                    combatCard.TouhouAncients_GoldSpent = deckCard.TouhouAncients_GoldSpent;
                    if (deckCard.TouhouAncients_GoldSpent >= MechanicalWarranty.GoldSpentThreshold && combatCard.Pile is { IsCombatPile: true })
                    {
                        await CardPileCmd.RemoveFromCombat(combatCard, skipVisuals: false);
                    }
                }
            }
        }

        foreach (var card in toRemove)
        {
            if (!card.HasBeenRemovedFromState)
            {
                await CardPileCmd.RemoveFromDeck(card);
            }
        }
    }
}
