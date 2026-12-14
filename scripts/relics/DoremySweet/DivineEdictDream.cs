using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

namespace TouhouAncients.Scripts.relics.DoremySweet;

/// <summary>
/// 神诏之梦：拾起时，失去 8 最大生命，再从 2 张形态牌中选一张加入牌组。
/// 「形态牌」= 稀有度为稀有、类型为能力、Entry 以 FORM 结尾的牌（先古形态因稀有度被排除）。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class DivineEdictDream : TouhouAncientRelics
{
    /// <summary>形态牌的 Entry 后缀。</summary>
    private const string FormEntrySuffix = "FORM";

    private const int OfferCount = 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HpLossVar(8m), new CardsVar(OfferCount)];

    public override bool HasUponPickupEffect => true;

    /// <summary>形态牌判定：稀有 + 能力 + Entry 以 FORM 结尾。</summary>
    private static bool IsFormCard(CardModel card)
        => card.Type == CardType.Power
           && card.Rarity == CardRarity.Rare
           && card.Id.Entry.EndsWith(FormEntrySuffix, StringComparison.Ordinal);

    public override async Task AfterObtained()
    {
        var player = base.Owner;
        if (player?.Creature == null) return;

        Flash();
        await CreatureCmd.LoseMaxHp(
            new ThrowingPlayerChoiceContext(),
            player.Creature,
            DynamicVars.HpLoss.BaseValue,
            cardSource: null);

        var options = RollFormCards(player);
        if (options.Count == 0) return;

        var selected = await CardSelectCmd.FromChooseACardScreen(
            new BlockingPlayerChoiceContext(), options, player, canSkip: false);
        if (selected == null) return;

        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(selected, PileType.Deck), 2f);
    }

    /// <summary>从全部卡池（各角色 + 共享池）不放回抽 2 张形态牌；按 Entry 排序，保证联机各端抽到同一组。</summary>
    private List<CardModel> RollFormCards(Player player)
    {
        // Uniform 不会掷稀有度，避免筛完没有对应稀有度而抛异常（照御阿礼·砚）
        var options = CardCreationOptions.ForNonCombatWithUniformOdds(ModelDb.AllCardPools, IsFormCard);

        var candidates = options.GetPossibleCards(player)
            .Distinct()
            .OrderBy(card => card.Id.Entry, StringComparer.Ordinal)
            .ToList();

        var rng = player.PlayerRng.Rewards;
        var result = new List<CardModel>();
        for (var i = 0; i < OfferCount && candidates.Count > 0; i++)
        {
            var picked = candidates[rng.NextInt(candidates.Count)];
            candidates.Remove(picked);
            result.Add(player.RunState.CreateCard(picked, player));
        }
        return result;
    }
}
