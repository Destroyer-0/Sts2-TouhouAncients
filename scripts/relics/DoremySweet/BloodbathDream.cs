using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace TouhouAncients.Scripts.relics.DoremySweet;

/// <summary>
/// 浴血之梦：拾起时，将 {Cards} 张撕咬与 1 张受伤加入你的牌组。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class BloodbathDream : TouhouAncientRelics
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromCardWithCardHoverTips<Maul>()
            .Concat(HoverTipFactory.FromCardWithCardHoverTips<Injury>());

    public override bool HasUponPickupEffect => true;

    public override async Task AfterObtained()
    {
        var player = base.Owner;
        if (player?.Creature == null) return;

        Flash();

        var results = new List<CardPileAddResult>();

        for (int i = 0; i < base.DynamicVars.Cards.IntValue; i++)
        {
            var maul = player.RunState.CreateCard<Maul>(player);
            results.Add(await CardPileCmd.Add(maul, PileType.Deck));
        }

        var injury = player.RunState.CreateCard<Injury>(player);
        results.Add(await CardPileCmd.Add(injury, PileType.Deck));

        CardCmd.PreviewCardPileAdd(results, 2f);
    }
}
