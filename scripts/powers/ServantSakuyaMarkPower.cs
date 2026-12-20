using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.cards;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 银刃幻葬：每次被指定都单独生成一个实例，<c>Amount</c> 就是那一次的基础伤害。
/// 结算由玩家的 <see cref="ServantSakuyaPower"/> 遍历实例，每个实例打「消耗数」段。
/// 图标数字用 <see cref="DisplayAmount"/> 改成显示消耗数；文本的 {HitDamage}/{TotalDamage} 是实时预览。
/// </summary>
public sealed class ServantSakuyaMarkPower : TouhouAncientPowerModel
{
    // 复用原版 PhantomBladesPower 图标
    public override string? CustomPackedIconPath => TouhouAncientCmd.CheckPathExists("res://images/atlases/power_atlas.sprites/phantom_blades_power.tres");
    public override string? CustomBigIconPath => TouhouAncientCmd.CheckPathExists("res://images/powers/phantom_blades_power.png");

    /// <summary>那一次打出的 CardPlay，结算时作归因。</summary>
    public CardPlay? Play { get; set; }

    // None 而不是 Debuff：Debuff 会被神器抵消，直接把这张牌的伤害吞掉
    public override PowerType Type => PowerType.None;

    // 只有 Counter 才会把 Amount 显示在图标上
    public override PowerStackType StackType => PowerStackType.Counter;

    // 每次指定都要独立实例，不能叠到已有实例上
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    // 图标数字改用本回合消耗数，Amount 仍留给那一次的基础伤害
    public override int DisplayAmount => base.DynamicVars["Exhausted"].IntValue;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<ServantSakuya>(), HoverTipFactory.FromKeyword(CardKeyword.Exhaust)]; 
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StringVar("Applier"), new IntVar("Exhausted", 0), new HitDamageVar(), new TotalDamageVar()];

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (applier != null)
        {
            ((StringVar)base.DynamicVars["Applier"]).StringValue = applier.Name;
        }
        RefreshExhausted();
        return base.AfterApplied(applier, cardSource);
    }

    public override Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        RefreshExhausted();
        return base.AfterCardExhausted(choiceContext, card, causedByEthereal);
    }

    private void RefreshExhausted()
    {
        base.DynamicVars["Exhausted"].BaseValue = ExhaustedThisTurn();
        InvokeDisplayAmountChanged();
    }

    // 悬停时现算单段伤害，走与结算相同的修正管线（力量/易伤/活力等）
    private decimal PreviewDamage()
    {
        if (Owner?.CombatState is not { } combatState) return Amount;
        return Hook.ModifyDamage(combatState.RunState, combatState, Owner, Applier, Amount,
            ValueProp.Move, Play?.Card, Play, ModifyDamageHookType.All, CardPreviewMode.None, out _);
    }

    // 先取整再乘：保证总伤害等于文本里每段伤害 × 张数
    private int PreviewHitDamage() => (int)PreviewDamage();

    private int PreviewTotalDamage() => PreviewHitDamage() * base.DynamicVars["Exhausted"].IntValue;

    // 文本里的 {HitDamage}/{TotalDamage} 靠重写 ToString 输出实时值，同 StringVar 的做法
    private sealed class HitDamageVar : DynamicVar
    {
        public HitDamageVar() : base("HitDamage", 0m) { }

        public override string ToString()
            => _owner is ServantSakuyaMarkPower mark ? mark.PreviewHitDamage().ToString() : "0";
    }

    private sealed class TotalDamageVar : DynamicVar
    {
        public TotalDamageVar() : base("TotalDamage", 0m) { }

        public override string ToString()
            => _owner is ServantSakuyaMarkPower mark ? mark.PreviewTotalDamage().ToString() : "0";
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
