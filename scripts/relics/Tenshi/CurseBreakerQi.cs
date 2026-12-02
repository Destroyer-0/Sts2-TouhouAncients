using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Rooms;
using TouhouAncients.Scripts.Afflictions;

namespace TouhouAncients.Scripts.relics;

[HarmonyPatch]
public static class CurseBreakerQiPatchs
{
    private static MethodBase TargetMethod()
    {
        return
            typeof(CardModel).GetMethod("CanPlay", new[]
            {
                typeof(UnplayableReason).MakeByRefType(),
                typeof(AbstractModel).MakeByRefType()
            });
    }

    public static void Postfix(CardModel __instance, ref bool __result, ref UnplayableReason reason,
        ref AbstractModel preventer)
    {
        try
        {
            if (__instance.Owner != null && __instance.Owner.GetRelic<CurseBreakerQi>() != null &&
                (__instance.Type == CardType.Curse || __instance.Affliction is Collateral))
            {
                if (!__result && reason.HasFlag(UnplayableReason.HasUnplayableKeyword))
                {
                    reason &= ~UnplayableReason.HasUnplayableKeyword;
                    if (reason == UnplayableReason.None)
                    {
                        __result = true;
                    }
                }
            }
        }
        catch (Exception e)
        {
            Log.Error(e.ToString());
        }
    }
}

/// <summary>
/// 天衍苦厄的发光提示：本场战斗还没打出过的诅咒牌置 ShouldGlowGold，预示打出后能拿奖励。
/// </summary>
[HarmonyPatch]
public static class CurseBreakerQiGlowPatch
{
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.ShouldGlowGold), MethodType.Getter)]
    [HarmonyPostfix]
    private static void ShouldGlowGoldPostfix(CardModel __instance, ref bool __result)
    {
        if (__result) return;

        try
        {
            // canonical 实例读 Owner 会抛异常（卡牌图鉴、悬停预览）
            if (__instance.IsCanonical) return;
            if (__instance.Owner is not { } owner) return;

            if (owner.GetRelic<CurseBreakerQi>()?.WillTriggerOn(__instance) == true)
            {
                __result = true;
            }
        }
        catch (Exception e)
        {
            Log.Error(e.ToString());
        }
    }
}

/// <summary>
/// 破厄真气：拾起时获得9张随机诅咒。可以打出诅咒牌，每张诅咒本场战斗首次打出时获得1力量、1能量并抽3张牌。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class CurseBreakerQi : TouhouAncientRelics
{
    /// <summary>本场战斗已触发过奖励的诅咒牌。</summary>
    private HashSet<CardModel> _playedCurses = [];

    public override bool HasUponPickupEffect => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromKeyword(CardKeyword.Unplayable),
        HoverTipFactory.ForEnergy(this),
    ];

    public override async Task AfterObtained()
    {
        var player = base.Owner;

        // 获得9张随机诅咒
        HashSet<CardModel> availableCurses =
            (from c in ModelDb.CardPool<CurseCardPool>()
                    .GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint)
                where c.CanBeGeneratedByModifiers
                where c.Type is CardType.Curse
                select c).ToHashSet();
        var rng = player.RunState.Rng.Shuffle;
        var cursesToAdd = availableCurses.ToList().UnstableShuffle(rng).Take(9).ToList();
        
        
        List<CardPileAddResult> results = new List<CardPileAddResult>();
        foreach (CardModel curse in cursesToAdd)
        {
            results.Add(await CardPileCmd.Add(player.RunState.CreateCard(curse, player), PileType.Deck));
        }

        CardCmd.PreviewCardPileAdd(results, 2f, CardPreviewStyle.MessyLayout);
        //await CardPileCmd.AddCursesToDeck(cursesToAdd, player);
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card.Type is CardType.Curse)
        {
            card.RemoveKeyword(CardKeyword.Unplayable);
        }

        return base.AfterCardEnteredCombat(card);
    }

    /// <summary>该诅咒牌本场战斗是否还会触发奖励（供卡面金色发光判定）。</summary>
    public bool WillTriggerOn(CardModel? card) =>
        card != null && card.Type == CardType.Curse && !_playedCurses.Contains(card);

    protected override void AfterCloned()
    {
        base.AfterCloned();
        _playedCurses = [];
    }

    // 每张诅咒牌本场战斗首次打出时获得奖励
    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != base.Owner) return;
        if (cardPlay.Card.Type != CardType.Curse) return;
        if (!_playedCurses.Add(cardPlay.Card)) return;

        Flash();
        await PowerCmd.Apply<StrengthPower>(context, base.Owner.Creature, 1m, base.Owner.Creature, null);
        await PlayerCmd.GainEnergy(1, base.Owner);
        await CardPileCmd.Draw(context, 3, base.Owner);
    }

    // 每场战斗重置；读档、异常中断等也靠这里兜底
    public override Task AfterCombatEnd(CombatRoom room)
    {
        _playedCurses.Clear();
        return base.AfterCombatEnd(room);
    }
}