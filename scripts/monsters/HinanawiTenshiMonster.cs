using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using TouhouAncients.Scripts.powers;

namespace TouhouAncients.Scripts.monsters;

/// <summary>
/// 比那名居天子：先古之民挑战 Boss。
/// 常规循环：天威镇世 → 天乖陆离，场上存活要石 ≥ 4 时跳过天乖陆离；
/// 天骄之傲触发后强制：无念无想 → 全人类的绯想天 → 天威镇世。
/// </summary>
public sealed class HinanawiTenshiMonster : TouhouAncientMonsterBase
{
    private const int PrideThreshold = 3;
    private const int EarthGuardianBlockRequired = 10;
    private const int KeystonesPerSummon = 1;
    private const int MaxKeystones = 4;
    private const int HisoutenHits = 3;
    private const int HisoutenStrength = 5;
    private const int MusouImmunityTurns = 1;

    protected override bool HasAnimation => false;

    // --- HP：普通 285 / 进阶 295 ---
    protected override int InitialHp => AscensionHelper.GetValueIfAscension(
        AscensionLevel.ToughEnemies, 295, 285);

    // --- 数值 ---
    private int HeavenlyAuthorityDamage => AscensionHelper.GetValueIfAscension(
        AscensionLevel.DeadlyEnemies, 19, 18);

    private int HeavenlyAuthorityPlating => AscensionHelper.GetValueIfAscension(
        AscensionLevel.DeadlyEnemies, 5, 4);

    private int AllHumanHisoutenDamage => AscensionHelper.GetValueIfAscension(
        AscensionLevel.DeadlyEnemies, 9, 8);

    // --- 状态机引用 ---
    private MoveState _musouMove = null!;
    private MoveState _allHumanHisoutenMove = null!;
    private MoveState _heavenlyAuthorityMove = null!;

    private int AliveKeystoneCount => base.CombatState.Enemies
        .Count(c => c is { Monster: HinanawiKeystoneMonster, IsDead: false });

    // --- 出生 Buff ---
    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        var choiceContext = new ThrowingPlayerChoiceContext();
        // 天骄之傲：Amount = 触发所需总回合数（固定 3）
        await PowerCmd.Apply<HeavenlyPridePower>(choiceContext, base.Creature, PrideThreshold, base.Creature, null);
        // 镇守大地：Amount = 距离下一次触发还需获得的格挡（初始 10）
        await PowerCmd.Apply<EarthGuardianPower>(choiceContext, base.Creature, EarthGuardianBlockRequired, base.Creature, null);
    }

    // --- 状态机 ---
    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        List<MonsterState> list = new List<MonsterState>();

        MoveState musou = new MoveState("MUSOU_MUSOU", MusouMusouMove, new BuffIntent())
        {
            MustPerformOnceBeforeTransitioning = true
        };
        MoveState allHumanHisouten = new MoveState("ALL_HUMAN_HISOUTEN", AllHumanHisoutenMove,
            new MultiAttackIntent(AllHumanHisoutenDamage, HisoutenHits), new BuffIntent());
        MoveState heavenlyAuthority = new MoveState("HEAVENLY_AUTHORITY", HeavenlyAuthorityMove,
            new SingleAttackIntent(HeavenlyAuthorityDamage), new BuffIntent());
        MoveState heavenlyEccentricity = new MoveState("HEAVENLY_ECCENTRICITY", HeavenlyEccentricityMove,
            new SummonIntent());

        // 天威镇世后：场上存活要石 ≥ 4 时跳过天乖陆离直接回到天威镇世（不显示该意图）
        ConditionalBranchState afterAuthority = new ConditionalBranchState("AFTER_AUTHORITY");
        afterAuthority.AddState(heavenlyAuthority, () => AliveKeystoneCount >= MaxKeystones);
        afterAuthority.AddState(heavenlyEccentricity, () => AliveKeystoneCount < MaxKeystones);

        musou.FollowUpState = allHumanHisouten;
        allHumanHisouten.FollowUpState = heavenlyAuthority;
        heavenlyAuthority.FollowUpState = afterAuthority;
        heavenlyEccentricity.FollowUpState = heavenlyAuthority;

        _musouMove = musou;
        _allHumanHisoutenMove = allHumanHisouten;
        _heavenlyAuthorityMove = heavenlyAuthority;

        list.Add(musou);
        list.Add(allHumanHisouten);
        list.Add(heavenlyAuthority);
        list.Add(heavenlyEccentricity);
        list.Add(afterAuthority);

        return new MonsterMoveStateMachine(list, heavenlyAuthority);
    }

    // --- 对外接口（Power 调用） ---

    /// <summary>
    /// 天骄之傲触发：强制下一次意图变为无念无想（无念无想 → 全人类的绯想天 → 天威镇世）。
    /// </summary>
    public void EnterMusouMusou()
    {
        if (base.Creature.IsDead) return;
        if (!base.IsMutable) return;

        _musouMove.FollowUpState = _allHumanHisoutenMove;
        _allHumanHisoutenMove.FollowUpState = _heavenlyAuthorityMove;
        _musouMove.MustPerformOnceBeforeTransitioning = true;
        SetMoveImmediate(_musouMove, forceTransition: true);
    }

    /// <summary>全人类的绯想天结束：重置天骄之傲的内部累计回合计数（DisplayAmount 重置为 3）。</summary>
    public void OnAllHumanHisoutenFinished()
    {
        base.Creature.GetPower<HeavenlyPridePower>()?.ResetTurnsWithoutDamage();
    }

    // --- 技能方法 ---

    /// <summary>无念无想：清除自身所有 Debuff，获得 1 回合免疫（易伤/虚弱/脆弱与所有伤害）。</summary>
    private async Task MusouMusouMove(IReadOnlyList<Creature> targets)
    {
        List<PowerModel> debuffs = base.Creature.Powers
            .Where(p => p.Type == PowerType.Debuff)
            .ToList();
        foreach (PowerModel debuff in debuffs)
        {
            await PowerCmd.Remove(debuff);
        }

        await PowerCmd.Apply<MusouMusouImmunityPower>(new ThrowingPlayerChoiceContext(), base.Creature,
            MusouImmunityTurns, base.Creature, null);
    }

    /// <summary>全人类的绯想天：3 段伤害并自身获得 5 力量，随后重置天骄之傲计数。</summary>
    private async Task AllHumanHisoutenMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(AllHumanHisoutenDamage)
            .FromMonster(this)
            .WithAttackerFx(null, AttackSfx)
            .WithHitFx("vfx/vfx_attack_slash")
            .WithHitCount(HisoutenHits)
            .Execute(null);
        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), base.Creature,
            HisoutenStrength, base.Creature, null);
        OnAllHumanHisoutenFinished();
    }

    /// <summary>天威镇世：造成伤害并获得覆甲。</summary>
    private async Task HeavenlyAuthorityMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(HeavenlyAuthorityDamage)
            .FromMonster(this)
            .WithAttackerFx(null, AttackSfx)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(null);
        await PowerCmd.Apply<PlatingPower>(new ThrowingPlayerChoiceContext(), base.Creature,
            HeavenlyAuthorityPlating, base.Creature, null);
    }

    /// <summary>天乖陆离：召唤要石（最多补至 4 个）。</summary>
    private async Task HeavenlyEccentricityMove(IReadOnlyList<Creature> targets)
    {
        for (int i = 0; i < KeystonesPerSummon; i++)
        {
            if (AliveKeystoneCount >= MaxKeystones) break;

            string slot = base.CombatState.Encounter?.GetNextSlot(base.CombatState) ?? string.Empty;
            if (string.IsNullOrEmpty(slot)) break;

            HinanawiKeystoneMonster keystone =
                (HinanawiKeystoneMonster)ModelDb.Monster<HinanawiKeystoneMonster>().ToMutable();
            await CreatureCmd.Add(keystone, base.CombatState, CombatSide.Enemy, slot);
        }
    }
}
