using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.CmdUtils;

/// <summary>基础伤害依赖受击者的攻击意图（如按目标当前生命计算）实现此接口。</summary>
public interface ITargetedAttackIntent
{
    /// <summary>对指定受击者的单段基础伤害，不含力量等修正。</summary>
    decimal GetBaseDamageAgainst(Creature target);
}

/// <summary>
/// 按指定受击者计算攻击意图伤害。
/// 原版 <see cref="AttackIntent.GetTotalDamage"/> 内部用 LocalContext.GetMe 当受击者，
/// 多人下各端算出的数值不同；写进存档属性或据此改战斗状态就会分叉，这类场合必须用本入口。
/// </summary>
public static class IntentDamageCmd
{
    /// <summary>单段伤害：按受击者取基础值，再走完整伤害修正管线。</summary>
    public static decimal PerHit(AttackIntent intent, Creature dealer, Creature defender, ValueProp props = ValueProp.Move)
    {
        if (intent.DamageCalc is not { } calc) return 0m;
        if (dealer.CombatState is not { } combatState) return 0m;

        decimal amount = intent is ITargetedAttackIntent targeted ? targeted.GetBaseDamageAgainst(defender) : calc();
        return Hook.ModifyDamage(combatState.RunState, combatState, defender, dealer, amount,
            props, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
    }

    /// <summary>意图总伤害：各攻击意图单段 × 段数。</summary>
    public static int Total(Creature dealer, Creature defender, ValueProp props = ValueProp.Move)
    {
        if (dealer.Monster is not { } monster) return 0;

        int total = 0;
        foreach (var intent in monster.NextMove.Intents)
        {
            if (intent is not AttackIntent attack) continue;
            // 与原版 GetSingleDamage 的取整方式保持一致
            total += Math.Max(0, (int)PerHit(attack, dealer, defender, props)) * Math.Max(1, attack.Repeats);
        }
        return total;
    }
}
