using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using TouhouAncients.Scripts.powers;

namespace TouhouAncients.Scripts.monsters;

/// <summary>
/// 要石：比那名居天子「天乖陆离」召唤的爪牙。
/// 平时循环使用地鸣；震撼大地倒计时归零（或被镇守大地削减至 0）时切换为轰坠：
/// 对所有玩家造成 10 点伤害并给予昏眩，随后自爆死亡消失。
/// </summary>
public sealed class HinanawiKeystoneMonster : TouhouAncientMonsterBase
{
    private const int GreatQuakeTurns = 5;
    private const int CrashDownDamage = 10;
    private const int CrashDownRinging = 1;
    private const int EarthGuardianBlockRequired = 10;

    public override bool IsPrimaryMonster => false;

    // --- HP：普通 50 / 进阶 45 ---
    protected override int InitialHp => AscensionHelper.GetValueIfAscension(
        AscensionLevel.ToughEnemies, 45, 50);

    // --- 数值 ---
    private int EarthRumbleDamage => AscensionHelper.GetValueIfAscension(
        AscensionLevel.DeadlyEnemies, 6, 5);

    // --- 状态机引用 ---
    private MoveState _crashDownMove = null!;

    // --- 出生 Buff ---
    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        var choiceContext = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<MinionPower>(choiceContext, base.Creature, 1m, base.Creature, null);
        await PowerCmd.Apply<EarthGuardianPower>(choiceContext, base.Creature, EarthGuardianBlockRequired, base.Creature, null);
        await PowerCmd.Apply<GreatQuakePower>(choiceContext, base.Creature, GreatQuakeTurns, base.Creature, null);
        // 镇守大地：Amount = 距离下一次触发还需获得的格挡（初始 10）
    }

    // --- 状态机 ---
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        List<MonsterState> list = new List<MonsterState>();

        MoveState earthRumble = new MoveState("EARTH_RUMBLE", EarthRumbleMove,
            new SingleAttackIntent(EarthRumbleDamage));
        MoveState crashDown = new MoveState("CRASH_DOWN", CrashDownMove,
            new SingleAttackIntent(CrashDownDamage), new DebuffIntent())
        {
            MustPerformOnceBeforeTransitioning = true
        };

        earthRumble.FollowUpState = earthRumble;
        crashDown.FollowUpState = crashDown;

        _crashDownMove = crashDown;

        list.Add(earthRumble);
        list.Add(crashDown);

        return new MonsterMoveStateMachine(list, earthRumble);
    }

    /// <summary>震撼大地倒计时归零：强制下一次行动变为轰坠。</summary>
    public void TriggerCrashDown()
    {
        if (!base.IsMutable) return;
        if (base.Creature.IsDead) return;

        _crashDownMove.MustPerformOnceBeforeTransitioning = true;
        SetMoveImmediate(_crashDownMove, forceTransition: true);
    }

    // --- 技能方法 ---

    /// <summary>地鸣：造成伤害。</summary>
    private async Task EarthRumbleMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(EarthRumbleDamage)
            .FromMonster(this)
            .WithAttackerFx(null, AttackSfx)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(null);
    }

    /// <summary>轰坠：对所有玩家造成 10 点伤害并给予昏眩，随后自爆死亡消失。</summary>
    private async Task CrashDownMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(CrashDownDamage)
            .FromMonster(this)
            .WithAttackerFx(null, AttackSfx)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(null);
        await PowerCmd.Apply<RingingPower>(new ThrowingPlayerChoiceContext(), targets,
            CrashDownRinging, base.Creature, null);

        if (!base.Creature.IsDead)
        {
            await CreatureCmd.Kill(base.Creature, force: true);
        }
    }
}
