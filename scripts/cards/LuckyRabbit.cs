using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.Combat;
using TouhouAncients.Scripts.badges;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.cards;

/// <summary>
/// 幸运白兔：0费技能。消耗（升级后去除）。
/// 抽牌，随机化手牌耗能。为本场战斗中手牌里费用为0的卡牌永久添加重放。
/// </summary>
[Pool(typeof(EventCardPool))]
public class LuckyRabbit : TouhouAncientCards
{
    public override string? Author => "小北";

    protected override bool AutoTriggerAnim => false;
    
    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Ancient;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.ReplayStatic)];
    

    public LuckyRabbit() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        if (player?.PlayerCombatState == null) return;

        PlayCloverVfx(player.Creature);

        // 抽牌
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, player);

        // 随机化所有手牌的耗能
        foreach (var card in player.PlayerCombatState.Hand.Cards)
        {
            // X 费牌的 Canonical 也是 0，必须显式排除
            if (card.EnergyCost.CostsX || card.EnergyCost.Canonical < 0) continue;
            var randomCost = player.RunState.Rng.CombatEnergyCosts.NextInt(4);
            card.EnergyCost.SetThisTurn(randomCost);
        }

        // 为本场战斗中手牌里费用为0的卡牌永久添加重放
        int zeroCostCount = 0;
        foreach (var card in player.PlayerCombatState.Hand.Cards)
        {
            if (card.EnergyCost.CostsX || card.EnergyCost.Canonical < 0) continue;
            if (card.EnergyCost.GetResolved() != 0) continue;
            card.BaseReplayCount++;
            zeroCostCount++;
        }

        if (zeroCostCount >= UltraLucky.RequiredZeroCostCards)
        {
            UltraLucky.Unlock(player);
        }
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }

    /// <summary>与「狡兔三窟」同款四叶草印记；纯视觉，不阻塞卡牌结算。</summary>
    private void PlayCloverVfx(Creature creature)
    {
        if (creature.GetCreatureNode() is not { } node) return;
        if (NTewiLuckyCloverVfx.Create(node.VfxSpawnPosition) is not { } clover) return;

        creature.GetVfxContainer()?.AddChildSafely(clover);
    }
}