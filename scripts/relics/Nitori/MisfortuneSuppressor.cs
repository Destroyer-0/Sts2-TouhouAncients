using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace TouhouAncients.Scripts.relics;

/// <summary>厄运抑制器</summary>
[Pool(typeof(EventRelicPool))]
public class MisfortuneSuppressor : TouhouAncientRelics
{
    private bool _usedThisCombat;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Fuel>(),
        HoverTipFactory.FromKeyword(CardKeyword.Ethereal)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1)
    ];

    public override Task BeforeCombatStart()
    {
        _usedThisCombat = false;
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _usedThisCombat = false;
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card.Owner != Owner || _usedThisCombat) return;
        if (card.Type != CardType.Curse) return;

        Flash();
        await CardPileCmd.Draw(choiceContext, 1m, Owner, fromHandDraw: false);

        if (!card.Keywords.Contains(CardKeyword.Ethereal) && card.Pile is { IsCombatPile: true })
        {
            var fuel = card.CardScope.CreateCard(ModelDb.Card<Fuel>(), Owner);
            await CardCmd.Transform(card, fuel);
            _usedThisCombat = true;
            Status = RelicStatus.Disabled;
        }
    }
}
