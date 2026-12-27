using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.relics;

/// <summary>支援鱼雷</summary>
[Pool(typeof(EventRelicPool))]
public class SupportTorpedo : TouhouAncientRelics
{
    private const int Threshold = 8;
    private const decimal BonusPercent = 50m;

    private int _counter;
    private bool _consumedThisPlay;

    public override bool ShowCounter => CombatManager.Instance.IsInProgress && !IsCanonical;
    public override int DisplayAmount => _counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Count", Threshold),
        new DynamicVar("Bonus", BonusPercent)
    ];

    public override Task BeforeCombatStart()
    {
        _counter = 0;
        _consumedThisPlay = false;
        Status = RelicStatus.Normal;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _counter = 0;
        _consumedThisPlay = false;
        Status = RelicStatus.Normal;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (_counter >= Threshold && dealer == Owner.Creature && props.IsPoweredAttack() && cardSource?.Type == CardType.Attack)
        {
            return 1m + BonusPercent / 100m;
        }
        return 1m;
    }

    public override Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (_counter >= Threshold && command.Attacker == Owner.Creature && command.DamageProps.IsPoweredAttack() && command.ModelSource is CardModel { Type: CardType.Attack })
        {
            _counter = 0;
            _consumedThisPlay = true;
            Status = RelicStatus.Normal;
            Flash();
            InvokeDisplayAmountChanged();
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner) return Task.CompletedTask;

        if (_consumedThisPlay)
        {
            _consumedThisPlay = false;
            return Task.CompletedTask;
        }

        if (_counter < Threshold)
        {
            _counter++;
            Status = _counter >= Threshold ? RelicStatus.Active : RelicStatus.Normal;
            InvokeDisplayAmountChanged();
        }
        return Task.CompletedTask;
    }
}
