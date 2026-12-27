using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.cards;

namespace TouhouAncients.Scripts.powers;

public class PlanetaryDevastationPower : TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.None;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(PlanetaryDevastation.DamageAmount, ValueProp.Unpowered),
        new PowerVar<VulnerablePower>(PlanetaryDevastation.VulnerableAmount)
    ];

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player || Owner.IsDead) return;
        Flash();
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), Owner, PlanetaryDevastation.DamageAmount, ValueProp.Unpowered, Applier, null, null);
        if (!Owner.IsDead)
        {
            await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), Owner, PlanetaryDevastation.VulnerableAmount, Applier, null);
        }
        await PowerCmd.Remove(this);
    }
}

public class NeutronSweepPower : TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.None;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(NeutronSweep.BaseDamage, ValueProp.Unpowered)
    ];

    public void Configure(decimal damage)
    {
        AssertMutable();
        DynamicVars.Damage.BaseValue = damage;
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player || Owner.IsDead) return;
        Flash();
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), Owner, DynamicVars.Damage.BaseValue, ValueProp.Unpowered, Applier, null, null);
        await PowerCmd.Remove(this);
    }
}

public class GlobalPacifierPower : TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.None;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(GlobalPacifier.BlockAmount, ValueProp.Unpowered)
    ];

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player || Owner.IsDead) return;
        Flash();

        if (Owner.Monster is { MoveStateMachine.StateLog.Count: > 0 } monster)
        {
            string nextMoveId = monster.MoveStateMachine.StateLog[^1].Id;
            await CreatureCmd.Stun(Owner, nextMoveId);
        }

        await CreatureCmd.GainBlock(Owner, GlobalPacifier.BlockAmount, ValueProp.Unpowered, null);
        await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), this, -1m, Applier, null);
    }
}

public class DivineDelugePower : TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.None;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(DivineDeluge.BaseDamage, ValueProp.Unpowered),
        new EnergyVar(DivineDeluge.BaseEnergy)
    ];

    public void Configure(decimal damage, int energy)
    {
        AssertMutable();
        DynamicVars.Damage.BaseValue = damage;
        DynamicVars.Energy.BaseValue = energy;
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player || Owner.IsDead) return;
        Flash();
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), Owner, DynamicVars.Damage.BaseValue, ValueProp.Unpowered, Applier, null, null);

        if (Applier?.Player is { } player && !player.Creature.IsDead)
        {
            int drawCount = Math.Max(0, CardPile.MaxCardsInHand - PileType.Hand.GetPile(player).Cards.Count);
            if (drawCount > 0)
            {
                await CardPileCmd.Draw(new ThrowingPlayerChoiceContext(), drawCount, player, fromHandDraw: false);
            }
            await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, player);
        }

        await PowerCmd.Remove(this);
    }
}
