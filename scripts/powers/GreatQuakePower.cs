using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using TouhouAncients.Scripts.monsters;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 震撼大地：挂在要石上的倒计时。
/// Amount 表示剩余回合数；玩家侧回合结束时减少 1，
/// 归零时强制要石下一次行动变为轰坠（对所有玩家造成 10 点伤害并给予昏眩后自爆）。
/// 镇守大地可通过 <see cref="ReduceCountdown"/> 额外减少倒计时。
/// </summary>
public sealed class GreatQuakePower : TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<RingingPower>()
    ];

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player) return;
        if (base.Owner.IsDead) return;

        await ReduceCountdown(choiceContext, 1);
    }

    /// <summary>减少倒计时；归零时触发要石轰坠并移除本能力。</summary>
    public async Task ReduceCountdown(PlayerChoiceContext choiceContext, int amount)
    {
        if (amount <= 0) return;
        if (base.Owner.IsDead) return;

        if (base.Amount <= amount)
        {
            Flash();
            if (base.Owner.Monster is HinanawiKeystoneMonster keystone)
            {
                keystone.TriggerCrashDown();
            }

            await PowerCmd.Remove(this);
        }
        else
        {
            Flash();
            await PowerCmd.ModifyAmount(choiceContext, this, -amount, null, null);
        }
    }
}