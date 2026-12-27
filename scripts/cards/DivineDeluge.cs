using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.powers;

namespace TouhouAncients.Scripts.cards;

/// <summary>天洪浩荡</summary>
[Pool(typeof(EventCardPool))]
public class DivineDeluge : TouhouAncientCards
{
    public override string? Author => "Stellaris";
    public const decimal BaseDamage = 25m;
    private const decimal UpgradeDamage = 5m;
    public const int BaseEnergy = 2;
    private const int UpgradeEnergy = 1;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.ForEnergy(this)];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, ValueProp.Unpowered),
        new EnergyVar(BaseEnergy)
    ];

    public DivineDeluge() : base(1, CardType.Skill, CardRarity.Event, TargetType.AnyEnemy, shouldShowInCardLibrary: true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null || cardPlay.Target.IsDead) return;
        var power = await PowerCmd.Apply<DivineDelugePower>(choiceContext, cardPlay.Target, 1m, Owner.Creature, this);
        power?.Configure(DynamicVars.Damage.BaseValue, DynamicVars.Energy.IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
        DynamicVars.Energy.UpgradeValueBy(UpgradeEnergy);
    }
}
