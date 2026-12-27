using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using TouhouAncients.Scripts.cards;

namespace TouhouAncients.Scripts.relics;

/// <summary>未知蓝图</summary>
[Pool(typeof(EventRelicPool))]
public class UnknownBlueprint : TouhouAncientRelics
{
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<MechanicalWarranty>()];

    public override async Task AfterObtained()
    {
        Flash();

        var candidates = KawashiroNitoriAncient.AllNitoriRelicTypes
            .Where(t => t != typeof(UnknownBlueprint))
            .Select(t => ModelDb.GetByIdOrNull<RelicModel>(ModelDb.GetId(t)))
            .OfType<TouhouAncientRelics>()
            .Where(r => Owner.Relics.All(owned => owned.Id != r.Id) && r.CanBeOffered(Owner))
            .OrderBy(r => r.Id.ToString(), StringComparer.Ordinal)
            .ToList();

        var picks = candidates
            .UnstableShuffle(Owner.RunState.Rng.Niche)
            .Take(2)
            .ToList();

        foreach (var relic in picks)
        {
            await RelicCmd.Obtain(relic.ToMutable(), Owner);
        }

        var curse = Owner.RunState.CreateCard(ModelDb.Card<MechanicalWarranty>(), Owner);
        var result = await CardPileCmd.Add(curse, PileType.Deck);
        CardCmd.PreviewCardPileAdd(result, 2f);
    }
}
