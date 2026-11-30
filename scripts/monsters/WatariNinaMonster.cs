using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.cards;
using TouhouAncients.Scripts.powers;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;

namespace TouhouAncients.Scripts.monsters;

/// <summary>
/// 渡里贝子：先古之民挑战 Boss，开局非满血。
/// 状态机固定循环：信息湍流 → 真伪诳语 → 宇宙冷漠 → 阴谋蜃影。
/// </summary>
public sealed class WatariNinaMonster : TouhouAncientMonsterBase
{
    protected override bool HasAnimation => false;

    private const int InformationFlowHits = 3;

    private const int CosmicIndifferenceBlock = 9;

    private const int InitialArtifact = 2;

    private const int InitialCreativeAi = 1;

    // --- 本地化 ---
    private static readonly LocString _startLine =
        new LocString("monsters", "TOUHOUANCIENTS-WATARI_NINA_MONSTER.moves.START.banter");
    
    private static readonly LocString _truthAndLieLine =
        new LocString("monsters", "TOUHOUANCIENTS-WATARI_NINA_MONSTER.moves.TRUTH_AND_LIE.banter");

    private static readonly LocString _cosmicIndifferenceLine =
        new LocString("monsters", "TOUHOUANCIENTS-WATARI_NINA_MONSTER.moves.COSMIC_INDIFFERENCE.banter");

    private static readonly LocString _mirageLine =
        new LocString("monsters", "TOUHOUANCIENTS-WATARI_NINA_MONSTER.moves.MIRAGE_CONSPIRACY.banter");

    private int InformationFlowDamage =>
        AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 4, 3);

    private int TruthAndLieDamage =>
        AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 8, 7);

    private int MirageConspiracyDamage =>
        AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 11, 10);

    private int CuriosityStrengthGain =>
        AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 2, 1);

    protected override int InitialHp =>
        AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 332, 320);

    private int StartingHp =>
        AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 233, 220);

    private int AwakenedShellHeal =>
        AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 12, 10);

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();

        if (base.Creature.CombatState is { } combatState)
        {
            decimal currentHp = Creature.ScaleHpForMultiplayer(
                StartingHp, combatState.Encounter, combatState.Players.Count, combatState.RunState.CurrentActIndex);
            base.Creature.SetCurrentHpInternal(currentHp);

            var choiceContext = new ThrowingPlayerChoiceContext();
            await PowerCmd.Apply<AwakenedShellPower>(
                choiceContext, base.Creature, AwakenedShellHeal, base.Creature, null);
            CuriosityPower? curiosity = await PowerCmd.Apply<CuriosityPower>(
                choiceContext, base.Creature, CuriosityStrengthGain, base.Creature, null);
            curiosity?.Configure(combatState.Players.Count);

            await PowerCmd.Apply<ArtifactPower>(choiceContext, base.Creature, InitialArtifact, base.Creature, null);

            await Cmd.Wait(0.75f);
            TalkCmd.Play(_startLine, base.Creature, VfxColor.White, VfxDuration.VeryLong);
            await Cmd.Wait(0.75f);
            // 战斗开始时给所有玩家 1 层创造性 AI
            foreach (Player player in combatState.Players)
            {
                if (player.Creature.IsDead) continue;
                await PowerCmd.Apply<CreativeAiPower>(
                    choiceContext, player.Creature, InitialCreativeAi, base.Creature, null);
            }
        }
        else
        {
            base.Creature.SetCurrentHpInternal(StartingHp);
        }
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState informationFlow = new("FRENZIED_INFORMATION_FLOW", InformationFlowMove,
            new MultiAttackIntent(InformationFlowDamage, InformationFlowHits));
        MoveState truthAndLie = new("TRUTH_AND_LIE", TruthAndLieMove,
            new SingleAttackIntent(TruthAndLieDamage), new StatusIntent(2));
        MoveState cosmicIndifference = new("COSMIC_INDIFFERENCE", CosmicIndifferenceMove,
            new DefendIntent(), new StatusIntent(1));
        MoveState mirageConspiracy = new("MIRAGE_CONSPIRACY", MirageConspiracyMove,
            new SingleAttackIntent(MirageConspiracyDamage), new CardDebuffIntent());

        informationFlow.FollowUpState = truthAndLie;
        truthAndLie.FollowUpState = cosmicIndifference;
        cosmicIndifference.FollowUpState = mirageConspiracy;
        mirageConspiracy.FollowUpState = informationFlow;

        return new MonsterMoveStateMachine(
            [informationFlow, truthAndLie, cosmicIndifference, mirageConspiracy], informationFlow);
    }

    private async Task InformationFlowMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(InformationFlowDamage)
            .FromMonster(this)
            .WithAttackerFx(null, AttackSfx)
            .WithHitFx("vfx/vfx_attack_slash")
            .WithHitCount(InformationFlowHits)
            .Execute(null);
    }

    private async Task TruthAndLieMove(IReadOnlyList<Creature> targets)
    {
        TalkCmd.Play(_truthAndLieLine, base.Creature, VfxColor.Purple, VfxDuration.VeryLong);

        await DamageCmd.Attack(TruthAndLieDamage)
            .FromMonster(this)
            .WithAttackerFx(null, AttackSfx)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(null);

        foreach (Creature target in targets.Where(target => !target.IsDead))
        {
            Player? player = target.Player;
            if (player == null) continue;

            CardPileAddResult[] statusCards = new CardPileAddResult[2];
            statusCards[0] = await CardPileCmd.AddGeneratedCardToCombat(
                base.CombatState.CreateCard<FictionalCity>(player),
                PileType.Draw, null, CardPilePosition.Random);
            statusCards[1] = await CardPileCmd.AddGeneratedCardToCombat(
                base.CombatState.CreateCard<FictionalCity>(player),
                PileType.Discard, null);

            if (LocalContext.IsMe(player))
            {
                CardCmd.PreviewCardPileAdd(statusCards);
                await Cmd.Wait(1f);
            }
        }
    }

    private async Task CosmicIndifferenceMove(IReadOnlyList<Creature> targets)
    {
        TalkCmd.Play(_cosmicIndifferenceLine, base.Creature, VfxColor.Blue, VfxDuration.VeryLong);

        await CreatureCmd.GainBlock(base.Creature, CosmicIndifferenceBlock, ValueProp.Move, null);

        foreach (Creature target in targets.Where(target => !target.IsDead))
        {
            Player? player = target.Player;
            if (player == null) continue;

            await CardPileCmd.AddToCombatAndPreview<Void>(
                player.Creature, PileType.Draw, 1, null, CardPilePosition.Random);
        }
    }

    /// <summary>造成伤害，并让玩家下回合把所有攻击/技能牌侵蚀为「阴谋」。</summary>
    private async Task MirageConspiracyMove(IReadOnlyList<Creature> targets)
    {
        TalkCmd.Play(_mirageLine, base.Creature, VfxColor.White, VfxDuration.VeryLong);
        await DamageCmd.Attack(MirageConspiracyDamage)
            .FromMonster(this)
            .WithAttackerFx(null, AttackSfx)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(null);

        var choiceContext = new ThrowingPlayerChoiceContext();
        foreach (Creature target in targets.Where(target => !target.IsDead))
        {
            if (target.Player == null) continue;
            await PowerCmd.Apply<ConspiracyMiragePower>(
                choiceContext, target, 1m, base.Creature, null);
        }
    }
}
