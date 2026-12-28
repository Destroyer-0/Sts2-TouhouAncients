using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.cardTags;
using TouhouAncients.Scripts.powers;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.cards;

/// <summary>
/// 罡气侍从：获得20（升级后25）格挡。本回合将格挡掉的攻击伤害转化为等量活力。
/// 多次打出时转化倍率叠加。
/// </summary>
[Pool(typeof(EventCardPool))]
public class ServantHongmeiling : TouhouAncientCards
{
    public override string? Author => "しらび";
    
    private const int energyCost = 2;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Ancient;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(18m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VigorPower>()];

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Minion };
    protected override IEnumerable<string> ExtraRunAssetPaths => [NRainbowQiVfx.ScenePath];
    public override bool GainsBlock => true;

    public ServantHongmeiling() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
        await PowerCmd.Apply<VigorOnBlockPower>(choiceContext, base.Owner.Creature, 50m, base.Owner.Creature, this);
        // 特效暂时隐藏
        // NRainbowQiVfx.Play(Owner.Creature);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Block.UpgradeValueBy(7m);
    }
}
