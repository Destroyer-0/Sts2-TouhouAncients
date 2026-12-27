using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.relics;

/// <summary>精密装甲</summary>
[Pool(typeof(EventRelicPool))]
public class PrecisionArmor : TouhouAncientRelics
{
    private const int InitialPlating = 7;
    private const int MaxTriggers = 5;

    private int _triggersRemaining = MaxTriggers;

    public override bool ShowCounter => _triggersRemaining > 0;
    public override int DisplayAmount => _triggersRemaining;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PlatingPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<PlatingPower>(InitialPlating),
        new DynamicVar("Triggers", MaxTriggers)
    ];

    public override async Task BeforeCombatStart()
    {
        _triggersRemaining = MaxTriggers;
        InvokeDisplayAmountChanged();
        Flash();
        await PowerCmd.Apply<PlatingPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, InitialPlating, Owner.Creature, null);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _triggersRemaining = MaxTriggers;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (creature != Owner.Creature || cardSource == null || amount <= 0m) return;
        if (_triggersRemaining <= 0) return;

        _triggersRemaining--;
        InvokeDisplayAmountChanged();

        if (Owner.Creature.GetPower<PlatingPower>() is { } plating)
        {
            Flash();
            await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), plating, -1m, Owner.Creature, null);
        }
    }
}
