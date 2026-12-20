using BaseLib.Commands;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.cardTags;
using TouhouAncients.Scripts.CmdUtils;
using TouhouAncients.Scripts.relics;

namespace TouhouAncients.Scripts.cards;

[Pool(typeof(EventCardPool))]
public class SatoriEye : TouhouAncientCards
{
    public override string? Author => "ひなすみれ";

    protected override bool AutoTriggerAnim => false;

    private const int energyCost = 0;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Ancient;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("SatoriScry", 5),
        new EnergyVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(TouhouAncientKeywords.TouhouAncientSatoriScry),
        base.EnergyHoverTip
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    public SatoriEye() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 卡牌没有图标闪光，改让给它发牌的第三只眼遗物闪一下做反馈
        Owner.GetRelic<TheThirdEye>()?.Flash();
        await SatoriScryCmd.SatoriScry(Owner, 5, choiceContext);
        EnergyCost.AddThisTurn(DynamicVars.Energy.IntValue);
    }

    protected override CardLocation GetResultLocationForCardPlay()
    {
        CardLocation baseLocation = base.GetResultLocationForCardPlay();
        if (baseLocation.pileType != PileType.Discard)
        {
            return baseLocation;
        }

        return new CardLocation(Owner, PileType.Hand, CardPilePosition.Top);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Energy.UpgradeValueBy(-1m);
    }
}