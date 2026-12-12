using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.powers;

namespace TouhouAncients.Scripts.cards;

/// <summary>
/// 时间仆从：生成2把小刀。回合结束时，本回合每消耗过一张牌，对目标造成4（5）点伤害。
/// </summary>
[Pool(typeof(EventCardPool))]
public class ServantSakuya : TouhouAncientCards
{
    public override string? Author => "しらび";
    
    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Ancient;
    private const TargetType targetType = TargetType.AnyEnemy;
    private const bool shouldShowInCardLibrary = true;
    
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Minion };

    protected override bool AutoTriggerAnim => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Shiv>(),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2),
        new DamageVar(6m, ValueProp.Move)
    ];

    public ServantSakuya() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(this.Owner.Creature, "Cast", this.Owner.Character.CastAnimDelay);
        // 1. 生成2把小刀
        await Shiv.CreateInHand(base.Owner, DynamicVars.Cards.IntValue, base.Owner.Creature.CombatState);

        // 2. 记录指定：每次打出独立生成一个标记实例，Amount = 那一次的基础伤害（不吃易伤/力量等预览修正）
        int damage = (int)DynamicVars.Damage.BaseValue;
        if (damage > 0 && cardPlay.Target is { IsEnemy: true } target)
        {
            if (await PowerCmd.Apply<ServantSakuyaMarkPower>(choiceContext, target, damage,
                    base.Owner.Creature, this) is { } mark)
            {
                mark.Play = cardPlay;
            }
        }

        // 3. 回合结束的结算交给隐藏 Power：Power 每个实例只派发一次 hook，多张副本不会重复结算
        await PowerCmd.Apply<ServantSakuyaPower>(choiceContext, base.Owner.Creature, 1m,
            base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }

    // /// <summary>
    // /// 旧实现：保留格挡并结束你的回合，开始一个没有抽牌阶段的额外回合。
    // /// </summary>
    // private bool _willTakeExtraTurn;
    // protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    // {
    //     var creature = base.Owner.Creature;
    //     await PowerCmd.Apply<BlurPower>(creature, 1m, creature, this);
    //     _willTakeExtraTurn = true;
    //     PlayerCmd.EndTurn(base.Owner, canBackOut: false);
    // }
    // public override bool ShouldTakeExtraTurn(Player player)
    // {
    //     return _willTakeExtraTurn && player == base.Owner;
    // }
    // public override async Task AfterTakingExtraTurn(Player player)
    // {
    //     if (player != base.Owner) return;
    //     _willTakeExtraTurn = false;
    //     var creature = player.Creature;
    //     var combatState = creature.CombatState;
    //     await PowerCmd.Apply<NoDrawPower>(creature, 1m, creature, this);
    //     int shivCount = IsUpgraded ? ShivCountUpgraded : ShivCount;
    //     await Shiv.CreateInHand(player, shivCount, combatState);
    // }
}
