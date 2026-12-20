using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.CardRewardAlternatives;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.TestSupport;
using TouhouAncients.Scripts.cards;
using TouhouAncients.Scripts.monsters;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 虚构都市的抽到计数。抽到叠一层并额外抽一张；层数达到 <see cref="Threshold"/> 起进入「被接管」状态，
/// 回合结束时按整组扣除 6 层（接管期间可能继续叠层），扣到不足 6 层就恢复正常。
/// 取 PowerType.None：Debuff 会被人工制品挡下、Buff 会被增益类效果放大，都会让计数失真（同 LuckyTrickCountPower）。
/// </summary>
public sealed class FictionalCityCountPower : TouhouAncientPowerModel
{
    internal const int Threshold = 6;

    private const string RemainingKey = "Remaining";

    /// <summary>单次接管的最多出牌数，与原版「低语耳环」一致。</summary>
    private const int MaxCardsToPlay = 13;

    private const string TakeoverStartKey = "TOUHOUANCIENTS-WATARI_NINA_MONSTER.TAKEOVER_START.banter";
    private const string TakeoverEndKey = "TOUHOUANCIENTS-WATARI_NINA_MONSTER.TAKEOVER_END.banter";
    private const string TakeoverOverflowKey = "TOUHOUANCIENTS-WATARI_NINA_MONSTER.TAKEOVER_OVERFLOW.banter";

    /// <summary>接管进行中：期间抽到虚构都市不再链式抽牌、不再重复接管（实例字段，天然按玩家隔离）。</summary>
    private bool _isTakingOver;

    /// <summary>在抽牌阶段命中阈值：手牌还没抽完，留到自动打牌阶段再接管（同低语耳环）。</summary>
    private bool _pendingTakeover;

    public override PowerType Type => PowerType.None;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(RemainingKey, Threshold)];

    /// <summary>层数由卡牌侧施加，这里负责「抽一」与接管触发。</summary>
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power != this || amount == 0m) return;
        Player? player = base.Owner.Player;
        if (player == null) return;

        int previousAmount = base.Amount - (int)amount;
        SyncMirageBg(player, expandFromZero: previousAmount <= 0 && base.Amount >= 1, slowFade: amount < 0m);

        if (amount <= 0m || _isTakingOver) return;

        // 只在「本次叠层跨过阈值」时接管：回合内层数已 ≥7 时再抽到不会重复接管
        if (base.Amount >= Threshold && base.Amount - (int)amount < Threshold)
        {
            Flash();

            // 抽牌阶段抽到的：手牌还在发，立刻接管会只打到半套手牌
            if (player.PlayerCombatState?.Phase == PlayerTurnPhase.Start)
            {
                _pendingTakeover = true;
                return;
            }

            await TakeOverAsync(choiceContext, player);
            return;
        }

        await CardPileCmd.Draw(choiceContext, FictionalCity.DrawPerDrawn, player);
        RefreshRemaining();
    }

    /// <summary>
    /// 抽牌阶段挂起的接管在这里执行：AutoPrePlay 阶段手牌已抽满，打牌与低语耳环同机制。
    /// </summary>
    public override async Task AfterAutoPrePlayPhaseEnteredLate(PlayerChoiceContext choiceContext, Player player)
    {
        if (!_pendingTakeover || player != base.Owner.Player) return;

        _pendingTakeover = false;
        if (base.Amount < Threshold || player.Creature.IsDead) return;

        await TakeOverAsync(choiceContext, player);
    }

    /// <summary>回合结束后按 7 层一组扣，扣到不足 7 层为止。</summary>
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        _pendingTakeover = false;

        if (!participants.Contains(base.Owner) || base.Amount < Threshold) return;

        Flash();
        while (base.Amount >= Threshold)
        {
            SetAmount(base.Amount - Threshold);
        }

        if (base.Amount <= 0)
        {
            await PowerCmd.Remove(this);
            return;
        }

        if (base.Owner.Player is { } player)
        {
            SyncMirageBg(player, expandFromZero: false, slowFade: true);
        }

        RefreshRemaining();
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        if (oldOwner.Player is { } player && LocalContext.IsMe(player))
        {
            NMirageDigitalBgVfx.FadeOutAndDismiss();
        }

        return Task.CompletedTask;
    }

    public override Task BeforeDeath(Creature creature)
    {
        NMirageCreatureFx.DetachCreature(creature);
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (base.Owner.Player is { } player && LocalContext.IsMe(player))
        {
            NMirageDigitalBgVfx.DismissImmediate();
        }

        NMirageCreatureFx.ClearAll();
        return Task.CompletedTask;
    }

    private void SyncMirageBg(Player player, bool expandFromZero, bool slowFade)
    {
        if (!LocalContext.IsMe(player)) return;
        NMirageDigitalBgVfx.SyncForPlayer(player, base.Amount, expandFromZero, slowFade);
    }

    /// <summary>
    /// 接管：按「能力→技能→攻击」、同类型内稀有度从高到低自动打出手牌（同级随机），
    /// 循环的无状态终止条件与自动出牌写法照原版「低语耳环」。
    /// </summary>
    private async Task TakeOverAsync(PlayerChoiceContext choiceContext, Player player)
    {
        ICombatState? combatState = player.Creature.CombatState;
        if (combatState == null || player.Creature.IsDead) return;

        Creature? speaker = GetSpeaker(player);
        PlayLine(player, TakeoverStartKey, speaker);
        // 全队伍可见：1 秒内渐变替换为全息影像材质，出牌结束后 1 秒内恢复
        NMirageCreatureFx.FadeInTakeoverHolo(player.Creature, NMirageCreatureFx.DefaultHoloTransitionSeconds);
        int played = 0;
        try
        {
            await Cmd.Wait(1.25f);
            _isTakingOver = true;
            // 接管期间压入自动选牌器，避免途中弹出选牌 UI
            using (RunManager.Instance.CardSelectorStack.PushSelector(player, new NinaCardSelector()))
            {
                int startTurn = player.PlayerCombatState?.TurnNumber ?? 0;
                for (; played < MaxCardsToPlay; played++)
                {
                    if (CombatManager.Instance.IsOverOrEnding) break;
                    if (CombatManager.Instance.IsPlayerReadyToEndTurn(player)) break;
                    if ((player.PlayerCombatState?.TurnNumber ?? 0) != startTurn) break;

                    CardModel? card = GetNextPlayableCard(player);
                    if (card == null) break;

                    Creature? target = GetTarget(card, combatState);
                    await card.SpendResources();
                    await CardCmd.AutoPlay(choiceContext, card, target, AutoPlayType.Default, skipXCapture: true);
                    await Cmd.CustomScaledWait(0.12f, 0.2f);
                }
            }
        }
        finally
        {
            _isTakingOver = false;
            NMirageCreatureFx.FadeOutTakeoverHolo(player.Creature, NMirageCreatureFx.DefaultHoloTransitionSeconds);
        }

        bool overflowed = played >= MaxCardsToPlay;
        await Cmd.Wait(1f);
        PlayLine(player, overflowed ? TakeoverOverflowKey : TakeoverEndKey, speaker);
        RefreshRemaining();
        // 与低语耳环一致：不结束回合，玩家仍可喝药水/手动结束
    }

    private void RefreshRemaining()
    {
        base.DynamicVars[RemainingKey].BaseValue = Math.Max(0, Threshold - base.Amount);
        InvokeDisplayAmountChanged();
    }

    /// <summary>贝子在场由她说，否则（非该 Boss）由玩家自己说。</summary>
    private static Creature GetSpeaker(Player player) =>
        player.Creature.CombatState?.Enemies
            .FirstOrDefault(enemy => enemy is { IsDead: false, Monster: WatariNinaMonster })
        ?? player.Creature;

    private static void PlayLine(Player player, string key, Creature speaker)
    {
        LocString line = new LocString("monsters", key);
        // {character} / {pronounObject} 由角色自己的本地化键提供
        player.Character.AddDetailsTo(line);
        TalkCmd.Play(line, speaker, VfxColor.Purple, VfxDuration.VeryLong);
    }

    private static int TypeTier(CardModel card) => card.Type switch
    {
        CardType.Power => 0,
        CardType.Skill => 1,
        CardType.Attack => 2,
        _ => 3,
    };

    /// <summary>同类型内：稀有 → 罕见 → 普通 → 基础，其余排最后。</summary>
    private static int RarityTier(CardModel card) => card.Rarity switch
    {
        CardRarity.Rare => 0,
        CardRarity.Uncommon => 1,
        CardRarity.Common => 2,
        CardRarity.Basic => 3,
        _ => 4,
    };

    private static CardModel? GetNextPlayableCard(Player player)
    {
        List<CardModel> playable = PileType.Hand.GetPile(player).Cards.Where(card => card.CanPlay()).ToList();
        if (playable.Count == 0) return null;

        int typeTier = playable.Min(TypeTier);
        List<CardModel> sameType = playable.Where(card => TypeTier(card) == typeTier).ToList();
        int rarityTier = sameType.Min(RarityTier);
        List<CardModel> pool = sameType.Where(card => RarityTier(card) == rarityTier).ToList();

        return player.RunState.Rng.CombatCardSelection.NextItem(pool);
    }

    private static Creature? GetTarget(CardModel card, ICombatState combatState) => card.TargetType switch
    {
        TargetType.AnyEnemy => combatState.HittableEnemies.FirstOrDefault(),
        TargetType.AnyAlly => card.Owner.RunState.Rng.CombatTargets.NextItem(
            combatState.Allies.Where(c => c != null && c.IsAlive && c.IsPlayer && c != card.Owner.Creature)),
        TargetType.AnyPlayer => card.Owner.Creature,
        _ => null,
    };

    /// <summary>接管期间的自动选牌器：按顺序取前 N 张。</summary>
    private sealed class NinaCardSelector : ICardSelector
    {
        public Task<IEnumerable<CardModel>> GetSelectedCards(IEnumerable<CardModel> options, int minSelect, int maxSelect)
            => Task.FromResult((IEnumerable<CardModel>)options.Take(maxSelect).ToList());

        public CardRewardSelection GetSelectedCardReward(
            IReadOnlyList<CardCreationResult> options,
            IReadOnlyList<CardRewardAlternative> alternatives)
            => new() { card = options.FirstOrDefault()?.Card };
    }
}

