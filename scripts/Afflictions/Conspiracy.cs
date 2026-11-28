using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using TouhouAncients.Scripts.cards;

namespace TouhouAncients.Scripts.Afflictions;

/// <summary>阴谋：打出这张牌时，向抽牌堆顶加入一张虚构都市。</summary>
public sealed class Conspiracy : TouhouAncientAfflictionModel
{
    public override bool HasExtraCardText => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromCardWithCardHoverTips<FictionalCity>();

    public override async Task OnPlay(PlayerChoiceContext choiceContext, Creature? target)
    {
        await CardPileCmd.AddToCombatAndPreview<FictionalCity>(
            base.Card.Owner.Creature, PileType.Draw, 1, null, CardPilePosition.Top);
    }
}
