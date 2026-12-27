using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace TouhouAncients.Scripts.relics;

/// <summary>物理学圣剑</summary>
[Pool(typeof(EventRelicPool))]
public class PhysicsExcalibur : TouhouAncientRelics
{
    private const decimal StrengthAmount = 2m;
    private const decimal VulnerableAmount = 2m;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StrengthPower>(StrengthAmount),
        new PowerVar<VulnerablePower>(VulnerableAmount)
    ];

    public override async Task BeforeCombatStart()
    {
        if (Owner.RunState.CurrentRoom is not CombatRoom { RoomType: RoomType.Elite or RoomType.Boss }) return;

        Flash();
        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, StrengthAmount, Owner.Creature, null);
        var enemies = Owner.Creature.CombatState?.HittableEnemies.ToList() ?? [];
        if (enemies.Count > 0)
        {
            await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), enemies, VulnerableAmount, Owner.Creature, null);
        }
    }
}
