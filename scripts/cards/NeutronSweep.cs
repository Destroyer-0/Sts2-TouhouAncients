using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.powers;

namespace TouhouAncients.Scripts.cards;

/// <summary>中子灭杀</summary>
[Pool(typeof(EventCardPool))]
public class NeutronSweep : TouhouAncientCards
{
    public override string? Author => "Stellaris";
    public const decimal BaseDamage = 40m;
    private const decimal UpgradeDamage = 15m;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BaseDamage, ValueProp.Unpowered)
    ];

    public NeutronSweep() : base(1, CardType.Skill, CardRarity.Event, TargetType.AnyEnemy, shouldShowInCardLibrary: true)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null || cardPlay.Target.IsDead) return;
        var power = await PowerCmd.Apply<NeutronSweepPower>(choiceContext, cardPlay.Target, 1m, Owner.Creature, this);
        power?.Configure(DynamicVars.Damage.BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
    }
}
