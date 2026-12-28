using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.cards;

/// <summary>
/// 魔法侍从：消耗2张牌，获得2（升级后3）能量。
/// </summary>
[Pool(typeof(EventCardPool))]
public class ServantPatchouli : TouhouAncientCards
{
    public override string? Author => "しらび";
    
    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Ancient;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Minion };
    protected override IEnumerable<string> ExtraRunAssetPaths => [NPhilosopherStonesVfx.ScenePath];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(2),
        new CardsVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromCardWithCardHoverTips<Dazed>().Append(HoverTipFactory.FromKeyword(CardKeyword.Ethereal));

    public ServantPatchouli() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.PlayerCombatState == null) return;
        if (base.Owner.Creature.CombatState == null) return;
        NPhilosopherStonesVfx.Play(Owner.Creature);
        List<CardModel> list = base.Owner.PlayerCombatState.Hand.Cards.ToList();
        foreach (var cardModel in list)
        {
            if (cardModel.Tags.Contains(CardTag.Minion)) continue;
            CardCmd.ApplyKeyword(cardModel, CardKeyword.Ethereal);
        }

        // 获得能量
        await PlayerCmd.GainEnergy(base.DynamicVars.Energy.BaseValue, base.Owner);
        
        List<CardModel> selected = new List<CardModel>();
        for (int index = 0; index < DynamicVars.Cards.IntValue; ++index)
            selected.Add(base.Owner.Creature.CombatState.CreateCard<Dazed>(Owner));
        await CardPileCmd.AddGeneratedCardsToCombat(selected, PileType.Hand, creator: base.Owner);
        //AddKeyword(CardKeyword.Unplayable);
    }
    
    protected override void OnUpgrade()
    {
        base.DynamicVars.Energy.UpgradeValueBy(1m);
    }

    // public override Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    // {
    //     RemoveKeyword(CardKeyword.Unplayable);
    //     return base.AfterTurnEnd(choiceContext, side);
    // }
}
