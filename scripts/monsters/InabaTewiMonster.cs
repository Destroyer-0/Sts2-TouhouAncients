using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.cards;
using TouhouAncients.Scripts.powers;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.monsters;

/// <summary>
/// 因幡帝：用「幸运」标记搅乱玩家出牌的兔子诈骗师。
/// 状态机：开运大纹 → 狡兔三窟 → 请君入瓮 →（回环）。
/// 欺诈魔术让进入手牌的牌有 33% 概率带「幸运」，打出不带幸运的牌会挨罚；
/// 狡兔三窟塞「幸运」戏法并给格挡；
/// 有偿的幸运达到 7 层后，幸运戏法变成留手时增加受到攻击伤害的状态牌。
/// </summary>
public sealed class InabaTewiMonster : TouhouAncientMonsterBase
{
    private const int LuckyTrickCardsPerMove = 2;
    private const int IntoTheTrapStrength = 1;

    // --- 立绘 ---
    private const string SpriteDir = "res://images/sprite/tewi/";
    private const string NormalSprite = SpriteDir + "tewi1.png";
    private const string BurrowsSprite = SpriteDir + "tewi2.png";
    private const string TrickSprite = SpriteDir + "tewi3.png";

    // --- 本地化 ---
    private static readonly LocString _intoTheTrapLine =
        new LocString("monsters", "TOUHOUANCIENTS-INABA_TEWI_MONSTER.moves.INTO_THE_TRAP.banter");

    private static readonly LocString _threeBurrowsLine =
        new LocString("monsters", "TOUHOUANCIENTS-INABA_TEWI_MONSTER.moves.THREE_BURROWS.banter");

    protected override bool HasAnimation => false;

    protected override int InitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 186, 176);

    private int GreatFortuneCrestDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 16, 15);

    private int IntoTheTrapDamage => 3;

    private int ThreeBurrowsBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 12, 10);
    private int IntoTheTrapHits => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 5, 4);
    private int ThreeBurrowsSkittish => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 6, 5);

    /// <summary>
    /// 首次施加由 PowerCmd 自动缩放；之后叠加走 ModifyAmount，不再经过缩放分支，
    /// 这里手动补上，保证 2 人下 7 → 14 → 21。
    /// </summary>
    private decimal NextSkittishAmount()
    {
        if (base.Creature.GetPower<SkittishPower>() is not { } skittish) return ThreeBurrowsSkittish;
        if (base.Creature.CombatState is not { } combatState || combatState.Players.Count <= 1)
            return ThreeBurrowsSkittish;

        return skittish.GetScaledAmountForMultiplayer(
            combatState, base.Creature, ThreeBurrowsSkittish, base.Creature, null);
    }

    /// <summary>任一玩家的「幸运」戏法计数达阀值后，狡兔三窟不再获得胆小（也不补回已移除的）。</summary>
    private bool CurseThresholdReached =>
        base.Creature.CombatState?.Players.Any(player =>
            player.Creature.GetPowerAmount<LuckyTrickCountPower>() >= LuckyTrickCountPower.CurseThreshold) == true;
    /// <summary>入瓮台词每位玩家各自只播一次，多人下互不影响。</summary>
    private readonly HashSet<ulong> _intoTheTrapBanterPlayers = new();

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();

        await PowerCmd.Apply<TricksterPower>(
            new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState greatFortuneCrest = new MoveState("GREAT_FORTUNE_CREST", GreatFortuneCrestMove,
            new SingleAttackIntent(GreatFortuneCrestDamage));
        MoveState threeBurrows = new MoveState("THREE_BURROWS", ThreeBurrowsMove,
            new StatusIntent(LuckyTrickCardsPerMove), new DefendIntent(), new BuffIntent());
        MoveState intoTheTrap = new MoveState("INTO_THE_TRAP", IntoTheTrapMove,
            new MultiAttackIntent(IntoTheTrapDamage, IntoTheTrapHits), new BuffIntent());

        greatFortuneCrest.FollowUpState = threeBurrows;
        threeBurrows.FollowUpState = intoTheTrap;
        intoTheTrap.FollowUpState = greatFortuneCrest;

        return new MonsterMoveStateMachine([greatFortuneCrest, threeBurrows, intoTheTrap], greatFortuneCrest);
    }

    private async Task GreatFortuneCrestMove(IReadOnlyList<Creature> targets)
    {
        SwitchVisual(NormalSprite);

        // 每位玩家头顶各落一颗萝卜，落地（击中帧）那一刻才结算伤害
        List<Task> landings = new();
        foreach (Creature target in targets)
        {
            if (target.GetCreatureNode() is not { } node) continue;
            if (NTewiCarrotDropVfx.Create(node.VfxSpawnPosition) is not { } carrot) continue;

            target.GetVfxContainer()?.AddChildSafely(carrot);
            landings.Add(carrot.Landed);
        }

        await DamageCmd.Attack(GreatFortuneCrestDamage)
            .FromMonster(this)
            .WithAttackerFx(null, AttackSfx)
            .WithHitFx(null, null, "blunt_attack.mp3")
            .AfterAttackerAnim(() => Task.WhenAll(landings))
            .Execute(null);
        NCombatRoom.Instance?.RadialBlur(VfxPosition.Left);
    }

    /// <summary>狡兔三窟：给每位玩家塞牌，四叶草渐隐结束后自己获得格挡与胆小。</summary>
    private async Task ThreeBurrowsMove(IReadOnlyList<Creature> targets)
    {
        SwitchVisual(BurrowsSprite);

        // 四叶草与塞牌并行，格挡/胆小等印记完全隐去再结算
        List<Task> clovers = new();
        foreach (Creature target in targets)
        {
            if (target.GetCreatureNode() is not { } node) continue;
            if (NTewiLuckyCloverVfx.Create(node.VfxSpawnPosition) is not { } clover) continue;

            target.GetVfxContainer()?.AddChildSafely(clover);
            clovers.Add(clover.Finished);
        }
        
        foreach (Creature target in targets)
        {
            Player? player = target.Player;
            if (player == null) continue;

            await CardPileCmd.AddToCombatAndPreview<LuckyTrick>(
                player.Creature, PileType.Hand, LuckyTrickCardsPerMove, null, CardPilePosition.Top);
        }

        await Task.WhenAll(clovers);
        await Cmd.Wait(0.35f);

        await CreatureCmd.GainBlock(base.Creature, ThreeBurrowsBlock, ValueProp.Move, null);

        if (!CurseThresholdReached)
        {
            await PowerCmd.Apply<SkittishPower>(
                new ThrowingPlayerChoiceContext(), base.Creature, NextSkittishAmount(), base.Creature, null);
        }
    }

    private async Task IntoTheTrapMove(IReadOnlyList<Creature> targets)
    {
        SwitchVisual(NormalSprite);
        await DamageCmd.Attack(IntoTheTrapDamage)
            .WithHitCount(IntoTheTrapHits)
            .FromMonster(this)
            .WithAttackerFx(null, $"event:/sfx/enemy/enemy_attacks/turret_operator/turret_operator_attack")
            .WithHitFx("vfx/vfx_scratch_impact")
            .Execute(null);

        await PowerCmd.Apply<StrengthPower>(
            new ThrowingPlayerChoiceContext(), base.Creature, IntoTheTrapStrength,
            base.Creature, null);
    }

    /// <summary>
    /// 玩家打出「幸运」戏法后的反应：恰好第 7 张时播入瓮台词（每人仅一次）并移除全部胆小，其余每张都播三窟，
    /// 并在未叠满前换 tewi3 到因幡帝下次行动。
    /// 用 AfterCardPlayed：此时 OnPlay 的计数已结算，能分辨出恰好是第 7 张。
    /// </summary>
    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is not LuckyTrick { Owner: { } owner }) return;

        int playCount = owner.Creature.GetPowerAmount<LuckyTrickCountPower>();
        if (playCount == LuckyTrickCountPower.CurseThreshold)
        {
            if (_intoTheTrapBanterPlayers.Add(owner.NetId))
                TalkCmd.Play(_intoTheTrapLine, base.Creature, VfxColor.Red);
            await PowerCmd.Remove<SkittishPower>(base.Creature);
            return;
        }

        TalkCmd.Play(_threeBurrowsLine, base.Creature, VfxColor.White);
        if (playCount < LuckyTrickCountPower.CurseThreshold) SwitchVisual(TrickSprite);
    }

    /// <summary>
    /// 静态立绘换图；图鉴预览 / 节点已销毁时取不到 Sprite2D，静默跳过。
    /// 朝向由 tscn 的 flip_h 决定，这里不动。
    /// </summary>
    private void SwitchVisual(string path)
    {
        if (!IsMutable) return;
        if (base.Creature.GetCreatureNode()?.Visuals.GetCurrentBody() is not Sprite2D sprite) return;

        Texture2D? texture = ResourceLoader.Load<Texture2D>(path, null, ResourceLoader.CacheMode.Reuse);
        if (texture != null) sprite.Texture = texture;
    }
}
