using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.cards;

/// <summary>延展手臂</summary>
[Pool(typeof(EventCardPool))]
public class ExtendableArm : TouhouAncientCards
{
    public override string? Author => "azmaya";
    private const int Cost = 1;
    private const decimal BaseBlock = 6m;
    private const decimal UpgradeBlock = 2m;
    private const int BaseCards = 1;
    private const int UpgradeCards = 1;
    public override bool UseAncientFrame => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(BaseBlock, ValueProp.Move),
        new CardsVar(BaseCards)
    ];

    public ExtendableArm() : base(Cost, CardType.Skill, CardRarity.Event, TargetType.Self, shouldShowInCardLibrary: true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        var drawPile = PileType.Draw.GetPile(Owner).Cards.ToList();
        if (drawPile.Count == 0) return;

        var picks = drawPile
            .UnstableShuffle(Owner.RunState.Rng.CombatCardSelection)
            .Take(DynamicVars.Cards.IntValue)
            .ToList();

        foreach (var card in picks)
        {
            await CardPileCmd.Add(card, PileType.Hand);
            if (card.IsUpgradable)
            {
                CardCmd.Upgrade(card);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UpgradeBlock);
        DynamicVars.Cards.UpgradeValueBy(UpgradeCards);
    }
}
