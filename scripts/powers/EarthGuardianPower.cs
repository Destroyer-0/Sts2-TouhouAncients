using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.monsters;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 镇守大地：挂在比那名居天子身上。
/// 天子每累计获得 Amount（10，多人按倍率放大）点格挡，使场上所有要石的震撼大地倒计时减少 1。
/// DisplayAmount 显示距离下一次触发还需获得的格挡数，{Amount} 仍是触发阈值。
/// </summary>
public sealed class EarthGuardianPower : TouhouAncientPowerModel
{
    private int _remaining;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool ShouldScaleInMultiplayer => true;

    public override int DisplayAmount => _remaining;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        _remaining = base.Amount;
        return Task.CompletedTask;
    }

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props,
        CardModel? cardSource)
    {
        if (creature != base.Owner) return;
        if (base.Owner.IsDead) return;
        if (amount <= 0m) return;
        if (base.Owner.CombatState is not { } combatState) return;

        if (_remaining <= 0) _remaining = base.Amount;

        _remaining -= (int)amount;
        int triggers = 0;
        while (_remaining <= 0)
        {
            triggers++;
            _remaining += base.Amount;
        }

        InvokeDisplayAmountChanged();

        if (triggers <= 0) return;

        var choiceContext = new ThrowingPlayerChoiceContext();
        for (int t = 0; t < triggers; t++)
        {
            Flash();
            List<Creature> keystones = combatState.Enemies
                .Where(c => c is { Monster: HinanawiKeystoneMonster, IsDead: false })
                .ToList();
            foreach (Creature keystone in keystones)
            {
                GreatQuakePower? quake = keystone.GetPower<GreatQuakePower>();
                if (quake != null)
                {
                    await quake.ReduceCountdown(choiceContext, 1);
                }
            }
        }
    }
}
