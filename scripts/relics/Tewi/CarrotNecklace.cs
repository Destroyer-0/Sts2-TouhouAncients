using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 萝卜项链：拾起时移除至多四张牌，商人移除卡牌服务价格翻倍。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class CarrotNecklace : TouhouAncientRelics
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    public override bool HasUponPickupEffect => true;

    public override async Task AfterObtained()
    {
        var prefs = new CardSelectorPrefs(base.SelectionScreenPrompt, 0, base.DynamicVars.Cards.IntValue);
        var selected = (await CardSelectCmd.FromDeckGeneric(base.Owner, prefs, x => x.IsRemovable)).ToList();

        if (selected.Count > 0)
        {
            Flash();
            await CardPileCmd.RemoveFromDeck(selected);
        }
    }

    public override Task BeforeRoomEntered(AbstractRoom room)
    {
        base.Status = room is MerchantRoom ? RelicStatus.Active : RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public override decimal ModifyMerchantPrice(Player player, MerchantEntry entry, decimal cost)
    {
        if (player != base.Owner) return cost;

        // 仅翻倍"移除卡牌"服务价格；此为纯查询钩子，不能在此调 Flash
        if (entry is MerchantCardRemovalEntry)
        {
            return cost * 2m;
        }
        return cost;
    }
}
