using System;
using System.Linq;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using TouhouAncients.Scripts.CmdUtils;

namespace TouhouAncients.Scripts.monsters;

/// <summary>
/// 梦想天生的动态伤害意图：单次伤害 = max(2, ceil(玩家当前生命 / 12))，共 6 段。
/// 伤害享受力量加成（GetSingleDamage 内部走 Hook.ModifyDamage 管线自动应用，无需额外处理）。
/// 注意：此意图仅用于显示，实际伤害在 <see cref="HakureiReimuMonster.FantasyNatureMove"/>
/// 中按每个目标玩家当前生命各自结算（公式见 FakeDreamFantasyPower）。
/// 每个玩家客户端各自计算：基础伤害取"本地玩家的当前生命"（LocalContext.GetMe），
/// 因此不同玩家看到自己生命对应的伤害数值，而不是全体统一的数值。
/// 因此 DamageCalc 只是显示值：任何写进同步状态（[SavedProperty]、跨端判定）的地方
/// 都不能直接用它，必须显式指定受击者自行计算。
/// </summary>
public sealed class DreamNatureIntent : MultiAttackIntent, ITargetedAttackIntent
{
    /// <summary>意图所属的怪物 Creature（用于解析本地玩家）。在 GetTotalDamage / GetIntentLabel 时记录。</summary>
    private Creature _owner = null!;

    public DreamNatureIntent() : base(2, 6)
    {
        // DamageCalc 为 protected setter，子类可访问。
        // 基类 GetSingleDamage 会用此委托计算基础伤害并应用力量修正，
        // 而此委托在调用前已被更新为按本地玩家当前生命计算的值。
        base.DamageCalc = () => DamageForLocalPlayer(_owner);
    }

    /// <summary>对指定受击者的单段基础伤害：max(2, ceil(受击者当前生命 / 12))。</summary>
    public decimal GetBaseDamageAgainst(Creature target)
        => Math.Max(2m, Math.Ceiling(target.CurrentHp / 12m));

    /// <summary>显示用：按本地玩家当前生命计算，解析失败时按 2 兜底。</summary>
    private decimal DamageForLocalPlayer(Creature owner)
    {
        if (owner?.CombatState != null && LocalContext.GetMe(owner.CombatState) is { } me)
        {
            return GetBaseDamageAgainst(me.Creature);
        }
        return 2m;
    }

    public override int GetTotalDamage(IEnumerable<Creature> targets, Creature owner)
    {
        _owner = owner;
        return base.GetTotalDamage(targets, owner);
    }

    public override LocString GetIntentLabel(IEnumerable<Creature> targets, Creature owner)
    {
        _owner = owner;
        return base.GetIntentLabel(targets, owner);
    }
}
