using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using TouhouAncients.Scripts.cards;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 银刃幻葬：每次被指定都单独生成一个实例，<c>Amount</c> 就是那一次的基础伤害。
/// 结算由玩家的 <see cref="ServantSakuyaPower"/> 遍历实例，每个实例打「消耗数」段。
/// </summary>
public sealed class ServantSakuyaMarkPower : TouhouAncientPowerModel
{
    /// <summary>那一次打出的 CardPlay，结算时作归因。</summary>
    public CardPlay? Play { get; set; }

    // None 而不是 Debuff：Debuff 会被神器抵消，直接把这张牌的伤害吞掉
    public override PowerType Type => PowerType.None;

    // 只有 Counter 才会把 Amount 显示在图标上
    public override PowerStackType StackType => PowerStackType.Counter;

    // 每次指定都要独立实例，不能叠到已有实例上
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<ServantSakuya>(), HoverTipFactory.FromKeyword(CardKeyword.Exhaust)]; 
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StringVar("Applier"), new IntVar("Exhausted", 0)];

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (applier != null)
        {
            ((StringVar)base.DynamicVars["Applier"]).StringValue = applier.Name;
            base.DynamicVars["Exhausted"].BaseValue = ExhaustedThisTurn();
        }
        return base.AfterApplied(applier, cardSource);
    }

    public override Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        base.DynamicVars["Exhausted"].BaseValue = ExhaustedThisTurn();
        return base.AfterCardExhausted(choiceContext, card, causedByEthereal);
    }

    private int ExhaustedThisTurn()
    {
        if (Owner.CombatState is not { } combatState) return 0;
        if (Applier is not { IsPlayer: true }) return 0;

        return CombatManager.Instance.History.Entries
            .OfType<CardExhaustedEntry>()
            .Count(e => e.HappenedThisTurn(combatState) && e.Card.Owner == Applier.Player);
    }
}
