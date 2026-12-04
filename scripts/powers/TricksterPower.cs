using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.cards;
using TouhouAncients.Scripts.Patches;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 欺诈魔术：进入玩家手牌的牌有 33% 概率被标记为「幸运」。
/// 打出不带「幸运」的牌时玩家受到伤害且该牌伤害降低；离开手牌即清除标记。
/// 标记集合放内部数据：同一场战斗只有一个本体，多人下天然共享。
/// </summary>
public class TricksterPower : TouhouAncientPowerModel
{
    /// <summary>进入手牌时被标记为「幸运」的概率。</summary>
    private const int LuckyChancePercent = 33;

    /// <summary>「幸运」标记的渲染定义（额外文本 / HoverTip / 四叶草 overlay 由 CardMarkPatch 统一处理）。</summary>
    public static readonly CardMarkStyle MarkStyle = new()
    {
        Id = "TouhouAncients.LuckyMark",
        LocTable = "powers",
        TitleKey = "TOUHOUANCIENTS-TRICKSTER_POWER.luckyTitle",
        DescriptionKey = "TOUHOUANCIENTS-TRICKSTER_POWER.luckyDescription",
        ExtraTextKey = "TOUHOUANCIENTS-TRICKSTER_POWER.luckyExtraText",
        ExtraTextTag = "green",
        OverlayScenePath = "res://scenes/cards/overlays/lucky_mark.tscn",
        Predicate = IsLuckyMarked,
        // 「幸运」戏法本身带幸运时不写额外文本，只保留光效
        ExtraTextPredicate = card => card is not LuckyTrick && IsLuckyMarked(card)
    };

    private static bool IsLuckyMarked(CardModel card) =>
        card.Owner is { } owner && FindFor(owner)?.IsLucky(card) == true;

    /// <summary>从玩家所在的战斗里找出本能力；没有时返回 null。</summary>
    public static TricksterPower? FindFor(Player player)
    {
        if (player.Creature.CombatState is not { } combatState) return null;

        foreach (Creature enemy in combatState.Enemies)
        {
            if (enemy.GetPower<TricksterPower>() is { } trickster) return trickster;
        }

        return null;
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Damage", 1m),
        new DynamicVar("DamageReduction", 50m)
    ];

    private sealed class Data
    {
        public readonly HashSet<CardModel> LuckyCards = new();

        /// <summary>打出后牌已离开手牌、标记被清，惩罚与否要在 BeforeCardPlayed 先记下。</summary>
        public readonly Dictionary<CardPlay, bool> PenalizedPlays = new();
    }

    protected override object InitInternalData() => new Data();

    public override PowerType Type => PowerType.None;

    public override PowerStackType StackType => PowerStackType.None;

    public bool IsLucky(CardModel? card) =>
        card != null && IsMutable && GetInternalData<Data>().LuckyCards.Contains(card);

    /// <summary>写标记并刷新卡面；状态没变时不重复刷新。</summary>
    public void SetLucky(CardModel card, bool lucky)
    {
        if (!IsMutable) return;

        bool changed = lucky
            ? GetInternalData<Data>().LuckyCards.Add(card)
            : GetInternalData<Data>().LuckyCards.Remove(card);
        if (changed) CardGlowPatch.RefreshHandCard(card);
    }

    /// <summary>「幸运」戏法：手牌里除戏法本身、不可打出的牌外全部重掷，并强制把性价比最高的一张攻击牌标为幸运。</summary>
    public void RerollLuckyHand(Player player)
    {
        if (!IsMutable) return;
        if (player.PlayerCombatState is not { } combatState) return;

        List<CardModel> candidates = [];
        foreach (CardModel card in combatState.Hand.Cards)
        {
            if (card is LuckyTrick) continue;

            // 不可打出的牌不带幸运，顺手摘掉可能残留的标记
            if (card.Keywords.Contains(CardKeyword.Unplayable))
            {
                SetLucky(card, false);
                continue;
            }

            candidates.Add(card);
            SetLucky(card, RollLucky(card));
        }

        CardModel? best = candidates
            .Where(card => card.Type == CardType.Attack)
            .OrderByDescending(DamagePerCost)
            .FirstOrDefault();
        if (best != null) SetLucky(best, true);
    }

    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (card.IsCanonical) return Task.CompletedTask;
        if (card.Owner?.Creature.IsPlayer != true) return Task.CompletedTask;

        PileType newPile = card.Pile?.Type ?? PileType.None;

        // Hand 与 Play 之外的区一律清（被放回抽牌堆/弃牌堆等），下次进手牌重新掷骰。
        if (newPile is not (PileType.Hand or PileType.Play))
        {
            SetLucky(card, false);
            return Task.CompletedTask;
        }

        // 进入手牌即重掷，从 Play 回手也一样
        if (newPile != PileType.Hand) return Task.CompletedTask;
        if (oldPileType == PileType.Hand) return Task.CompletedTask;

        // 不可打出的牌一律不标（诅咒 / 状态等）
        if (card.Keywords.Contains(CardKeyword.Unplayable)) SetLucky(card, false);
        else if (card is LuckyTrick trick) SetLucky(card, !trick.IsCursed);
        else SetLucky(card, RollLucky(card));
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (!IsMutable) return 1m;
        if (!props.IsPoweredCardOrMonsterMoveBlock()) return 1m;
        if (cardSource?.Owner?.Creature.IsPlayer != true) return 1m;

        bool penalized = cardPlay != null &&
                         GetInternalData<Data>().PenalizedPlays.TryGetValue(cardPlay, out bool recorded)
            ? recorded
            : !IsLucky(cardSource);

        return penalized ? 1m - base.DynamicVars["DamageReduction"].BaseValue / 100m : 1m;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (!IsMutable) return Task.CompletedTask;

        CardModel card = cardPlay.Card;
        if (card.Owner?.Creature.IsPlayer == true)
            GetInternalData<Data>().PenalizedPlays[cardPlay] = !IsLucky(card);
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!IsMutable) return;
        if (!GetInternalData<Data>().PenalizedPlays.Remove(cardPlay, out bool penalized) || !penalized) return;

        await CreatureCmd.Damage(choiceContext, cardPlay.Card.Owner.Creature,
            base.DynamicVars["Damage"].BaseValue, ValueProp.Unpowered | ValueProp.Move, null, null);
    }

    private static bool RollLucky(CardModel card) =>
        card.Owner.RunState.Rng.CombatCardGeneration.NextInt(100) < LuckyChancePercent;

    /// <summary>面板伤害 /（耗能 + 1）；X 费分母按 1。</summary>
    private static decimal DamagePerCost(CardModel card)
    {
        decimal denominator = card.EnergyCost.CostsX ? 1m : card.EnergyCost.GetResolved() + 1m;

        decimal damage = 0m;
        if (card.DynamicVars.ContainsKey("CalculatedDamage"))
            damage = card.DynamicVars.CalculatedDamage.Calculate(null);
        else if (card.DynamicVars.ContainsKey("Damage"))
            damage = card.DynamicVars.Damage.BaseValue;
        else if (card.DynamicVars.ContainsKey("OstyDamage"))
            damage = card.DynamicVars.OstyDamage.BaseValue;

        return damage / System.Math.Max(denominator, 1m);
    }
}
