using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Saves.Runs;
using TouhouAncients.Scripts.cards;
using TouhouAncients.Scripts.monsters;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 幻灭三叉戟：拾起时将未名妖魔加入牌组，并获得一只随机颜色的环绕 UFO 宠物。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class DisillusionTrident : TouhouAncientRelics
{
    private string _skin = SkinOptions[0];

    public static string[] SkinOptions => ["red", "blue", "green"];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1),
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromCardWithCardHoverTips<NamelessYoukai>();

    public override bool HasUponPickupEffect => true;

    public override bool SpawnsPets => true;

    [SavedProperty]
    public string Skin
    {
        get => _skin;
        set
        {
            AssertMutable();
            _skin = value;
        }
    }

    public override async Task AfterObtained()
    {
        Skin = new Rng(base.Owner, base.Id, 0uL).NextItem(SkinOptions) ?? SkinOptions[0];
        CardModel card = base.Owner.RunState.CreateCard<NamelessYoukai>(base.Owner);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(card, PileType.Deck), 2f);
        if (CombatManager.Instance.IsInProgress)
        {
            await SummonPet();
        }
    }

    public override async Task BeforeCombatStart()
    {
        await SummonPet();
    }

    private async Task SummonPet()
    {
        await PlayerCmd.AddPet<UfoPetMonster>(base.Owner);
    }
}
