using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;
using TouhouAncients.Scripts.Enchantment;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 亡灵提灯：从15张无色牌中选择至多5张加入牌组，为这些牌附魔：付丧之力5。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class GhostLantern : TouhouAncientRelics
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new StringVar("EnchantmentName", ModelDb.Enchantment<Tsukumogami>().Title.GetFormattedText()),
        new DynamicVar("Amount", 15),
        new DynamicVar("SelectNum", 5),
        new DynamicVar("EnchantAmount", 5)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromEnchantment<Tsukumogami>(5);

    public override bool HasUponPickupEffect => true;

    /// <summary>
    /// 拾起时：选15张无色牌中的至多5张加入牌组，附魔付丧之力5。
    /// </summary>
    public override async Task AfterObtained()
    {
        var player = base.Owner;
        if (player == null) return;

        // 获取无色牌池，生成15张
        var colorlessPool = ModelDb.CardPool<ColorlessCardPool>();
        var options = CardCreationOptions.ForNonCombatWithUniformOdds(
                new[] { colorlessPool },
                _ => true)
            .WithFlags(CardCreationFlags.NoRarityModification
                       | CardCreationFlags.NoCardPoolModifications);

        var created = CardFactory.CreateForReward(player, (int)base.DynamicVars["Amount"].BaseValue, options);

        var tsukumogami = ModelDb.Enchantment<Tsukumogami>();
        var creationResults = new List<CardCreationResult>();
        foreach (var option in created)
        {
            var card = option.Card;

            if (card.Enchantment != null)
            {
                CardCmd.ClearEnchantment(card);
            }
            if (!tsukumogami.CanEnchant(card)) continue;

            option.ModifyCard(EnchantCard(card), this);
            creationResults.Add(option);
        }
        // 网格多选
        var selected = (await CardSelectCmd.FromSimpleGridForRewards(
                new BlockingPlayerChoiceContext(),
                creationResults,
                player,
                new CardSelectorPrefs(base.SelectionScreenPrompt, 0, base.DynamicVars["SelectNum"].IntValue)))
            .ToList();

        if (selected.Count <= 0) return;

        var results = new List<CardPileAddResult>();
        // 附魔付丧之力并加入牌组
        foreach (var card in selected)
        {
            results.Add(await CardPileCmd.Add(card, PileType.Deck));
        }
        CardCmd.PreviewCardPileAdd(results);
    }


    private CardModel EnchantCard(CardModel card)
    {
        var enchanted = base.Owner.RunState.CloneCard(card);
        CardCmd.Enchant<Tsukumogami>(enchanted, (int)base.DynamicVars["EnchantAmount"].BaseValue);
        return enchanted;
    }
}