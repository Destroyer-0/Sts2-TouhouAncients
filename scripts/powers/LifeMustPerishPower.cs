using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 生者必灭之理的计数 Power。
/// 4个回合后，清除所有敌人的人工制品并给予9999层灾厄。
/// 每次受到伤害，延长1回合触发时机并给予自身10灾厄。
/// </summary>
public class LifeMustPerishPower : TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("DoomAmount", 9999m),
        new DynamicVar("SelfDoomAmount", 8m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ArtifactPower>(),
        HoverTipFactory.FromPower<DoomPower>()
    ];


    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if (target != base.Owner) return;
        if (result.UnblockedDamage <= 0) return;
        if (props.HasFlag(ValueProp.Unblockable)) return;

        Flash();
        // 延长1回合（增加层数即延长）
        await PowerCmd.ModifyAmount(choiceContext, this, 1, null, null, true);
        // 给予自身灾厄
        await PowerCmd.Apply<DoomPower>(choiceContext, base.Owner, base.DynamicVars["SelfDoomAmount"].BaseValue, base.Owner, null);
    }

    /// <summary>
    /// 在玩家回合开始时减少计数
    /// </summary>
    public override async Task AfterSideTurnEndLate(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != base.Owner.Side) return;
        if (Owner.CombatState == null) return;
        if (!participants.Contains(base.Owner))
        {
            return;
        }
        if (base.Owner.IsDead) return;
        // 减少计数

        if (Amount <= 1)
        {
            Flash();

            // 粉紫炮弹砸向敌方半场（照原版 EndOfDays，只换颜色）
            if (VfxCmd.GetSideCenterFloor(CombatSide.Enemy, Owner.CombatState) is { } sideCenter
                && NLargeMagicMissileVfx.Create(sideCenter, new Color("c56ce8")) is { } missile)
            {
                NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(missile);
                await Cmd.Wait(missile.WaitTime);
            }

            // 触发：清除所有敌人的人工制品并给予9999层灾厄
            var enemies = Owner.CombatState.GetOpponentsOf(base.Owner).Where(e => e.IsAlive);
            foreach (var enemy in enemies)
            {
                // 清除人工制品
                if (enemy.HasPower<ArtifactPower>())
                {
                    await PowerCmd.Remove<ArtifactPower>(enemy);
                }

                // 给予灾厄
                await PowerCmd.Apply<DoomPower>(choiceContext, enemy, base.DynamicVars["DoomAmount"].BaseValue, base.Owner, null);
            }

            // 移除自身
            await PowerCmd.Remove(this);
        }
        else
        {
            Flash();
            await PowerCmd.Decrement(this);
        }
    }
}