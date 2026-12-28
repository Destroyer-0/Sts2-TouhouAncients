using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Runs;
using TouhouAncients.Scripts.CmdUtils;

namespace TouhouAncients.Scripts.cards;

/// <summary>
/// 幻想万象录：任务牌，进第二幕时二选一变形为「尘封魔典 / 古老牙齿」给出的那张先古牌，
/// 或本 mod / AKYUUMOD 的额外选项。
/// </summary>
[Pool(typeof(EventCardPool))]
public class FantasyChronicleCard : TouhouAncientCards
{
    private const string CardListKey = "CardList";

    // ModelId 的 Category 是 "CARD"/"RELIC"，Entry 才是带 mod 前缀的完整串
    private const string AkyuuCardEntry = "AKYUUMOD-GENSOKYO_CHRONICLE";
    private const string AkyuuMissionEntry = "AKYUUMOD-MISSION";

    private ModelId? _dustyTomeCard;
    private SerializableCard? _toothCard;
    private bool _offered;

    /// <summary>「尘封魔典」对应的先古牌（拾起时已按角色池掷定）。</summary>
    [SavedProperty]
    public ModelId? DustyTomeCard
    {
        get => _dustyTomeCard;
        set
        {
            AssertMutable();
            _dustyTomeCard = value;
            RefreshCardList();
        }
    }

    /// <summary>「古老牙齿」对应的升华牌；牌组里没有可升华的起手牌时为 null，该选项不出现。</summary>
    [SavedProperty]
    public SerializableCard? ToothCard
    {
        get => _toothCard;
        set
        {
            AssertMutable();
            _toothCard = value;
            RefreshCardList();
        }
    }

    public override bool CanBeGeneratedByModifiers => false;
    public override bool CanBeGeneratedInCombat => false;
    public override int MaxUpgradeLevel => 0;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];

    // 图鉴直接用 canonical 实例渲染描述，这里必须先垫上固定候选，否则 {CardList} 为空
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            StringListVar list = new(CardListKey);
            list.Set(BuildCardNames(null, null));
            return [list];
        }
    }

    /// <summary>候选牌的卡面提示；AKYUUMOD 是否在场在悬停时才判定，读档换 mod 列表也能跟上。</summary>
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            List<IHoverTip> tips = [];

            if (_dustyTomeCard != null)
                tips.Add(HoverTipFactory.FromCard(SaveUtil.CardOrDeprecated(_dustyTomeCard), upgrade: true));

            if (_toothCard?.Id != null)
                tips.Add(HoverTipFactory.FromCard(
                    SaveUtil.CardOrDeprecated(_toothCard.Id), _toothCard.CurrentUpgradeLevel > 0));

            tips.AddRange(HoverTipFactory.FromCardWithCardHoverTips<GensokyoChronicle>());
            tips.AddRange(HoverTipFactory.FromCardWithCardHoverTips<SpireHeroesLegend>());

            if (FindAkyuuCard() is { } modCard) tips.Add(HoverTipFactory.FromCard(modCard));

            return tips;
        }
    }

    public FantasyChronicleCard() : base(-1, CardType.Quest, CardRarity.Quest, TargetType.None, shouldShowInCardLibrary: true)
    {
    }

    protected override void AfterCloned()
    {
        base.AfterCloned();
        // 读档后 AKYUUMOD 是否在场要重新判定，候选名称跟着重算
        RefreshCardList();
    }

    public override async Task AfterActEntered()
    {
        if (_offered) return;
        Player? player = base.Owner;
        if (player?.Creature == null) return;
        if (!PileType.Deck.GetPile(player).Cards.Contains(this)) return;

        CardModel? akyuuCard = FindAkyuuCard();
        List<CardModel> candidates = BuildCandidates(player, akyuuCard);
        if (candidates.Count == 0) return;

        // 同一次进幕可能有多个面板（多张本牌、或别的遗物），交给闸门排队
        await ActEntryPanelQueue.Run(player, async () =>
        {
            _offered = true;
            // 候选 4~5 张，FromChooseACardScreen 超过 3 张会抛异常，只能用网格
            CardSelectorPrefs prefs = new(base.SelectionScreenPrompt, 1) { Cancelable = false };
            CardModel? picked = (await CardSelectCmd.FromSimpleGrid(
                new BlockingPlayerChoiceContext(), candidates, player, prefs)).FirstOrDefault();
            if (picked == null) return;
            await CardCmd.Transform(this, picked);
            if (akyuuCard != null && picked.Id == akyuuCard.Id) await GrantAkyuuMission(player);
        });
    }

    private List<CardModel> BuildCandidates(Player player, CardModel? akyuuCard)
    {
        List<CardModel> list = [];

        if (_dustyTomeCard != null)
        {
            CardModel dusty = player.RunState.CreateCard(SaveUtil.CardOrDeprecated(_dustyTomeCard), player);
            list.Add(dusty);
        }

        if (BuildToothCard(player) is { } tooth) list.Add(tooth);

        list.Add(player.RunState.CreateCard<GensokyoChronicle>(player));
        list.Add(player.RunState.CreateCard<SpireHeroesLegend>(player));

        if (akyuuCard != null) list.Add(player.RunState.CreateCard(akyuuCard, player));

        return list;
    }

    private CardModel? BuildToothCard(Player player)
    {
        if (_toothCard?.Id == null) return null;

        CardModel card = player.RunState.CreateCard(SaveUtil.CardOrDeprecated(_toothCard.Id), player);
        return card;
    }

    /// <summary>AKYUUMOD 的卡在不在 == 该 mod 有没有加载。</summary>
    internal static CardModel? FindAkyuuCard() => FindModel<CardModel>("CARD", AkyuuCardEntry);

    /// <summary>按 Entry 找模型；ID 字典区分大小写，直查落空再扫一遍类型兜底。</summary>
    private static T? FindModel<T>(string category, string entry) where T : AbstractModel
    {
        T? direct = ModelDb.GetByIdOrNull<T>(new ModelId(category, entry));
        if (direct != null) return direct;

        foreach (Type type in ModelDb.AllAbstractModelSubtypes)
        {
            if (!type.IsSubclassOf(typeof(T))) continue;

            ModelId id = ModelDb.GetId(type);
            if (!string.Equals(id.Entry, entry, StringComparison.OrdinalIgnoreCase)) continue;

            if (ModelDb.GetByIdOrNull<T>(id) is { } found) return found;
        }

        return null;
    }

    private static async Task GrantAkyuuMission(Player player)
    {
        RelicModel? relic = FindModel<RelicModel>("RELIC", AkyuuMissionEntry);
        if (relic == null) return;
        if (player.Relics.Any(owned => owned.Id == relic.Id)) return;

        await RelicCmd.Obtain(relic.ToMutable(), player);
    }

    private void RefreshCardList()
        => ((StringListVar)base.DynamicVars[CardListKey]).Set(BuildCardNames(_dustyTomeCard, _toothCard));

    /// <summary>候选牌名；图鉴/未掷定时两张随机牌为 null，只列固定选项。</summary>
    private static List<string> BuildCardNames(ModelId? dustyTome, SerializableCard? tooth)
    {
        List<string> names = [];

        if (dustyTome != null) names.Add($"[gold]{SaveUtil.CardOrDeprecated(dustyTome).Title}[/gold]");
        if (tooth?.Id != null) names.Add($"[gold]{SaveUtil.CardOrDeprecated(tooth.Id).Title}[/gold]");
        names.Add($"[gold]{ModelDb.Card<GensokyoChronicle>().Title}[/gold]");
        names.Add($"[gold]{ModelDb.Card<SpireHeroesLegend>().Title}[/gold]");
        // 金色会盖掉内层颜色，阿求 mod 的卡只能整项换粉色
        if (FindAkyuuCard() is { } modCard) names.Add($"[pink]{modCard.Title}[/pink]");

        return names;
    }
}
