using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.cards;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 时间仆从的回合结束结算载体。Power 在监听器里每个实例只出现一次，
/// 所以多张副本、单张多次打出都只结算一遍（卡牌字段累加会被逐实例重复调用）。
/// 隐藏不显示，也不吃本地化。
/// </summary>
public sealed class ServantSakuyaPower : TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner.Player) return;

        try
        {
            await SettleAsync(choiceContext, player);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"ServantSakuyaPower BeforeFlush error: {ex}\n{ex.StackTrace}");
            throw;
        }
        finally
        {
            // 每回合按打出重新施加，结算完即撤，避免额外回合里被残留实例影响
            if (base.Owner.HasPower<ServantSakuyaPower>())
            {
                await PowerCmd.Remove(this);
            }
        }
    }

    private async Task SettleAsync(PlayerChoiceContext choiceContext, Player player)
    {
        ICombatState? combatState = player.Creature.CombatState;
        if (combatState == null) return;
        if (!player.Creature.IsAlive) return;

        // 统计本回合消耗过的牌数
        int exhaustedCount = CombatManager.Instance.History.Entries
            .OfType<CardExhaustedEntry>()
            .Count(e => e.HappenedThisTurn(combatState) && e.Card.Owner == player);
        if (exhaustedCount <= 0) return;

        // 每个实例 = 一次指定，Amount 就是那一次的伤害
        var marks = new List<(Creature Target, ServantSakuyaMarkPower Mark)>();
        CardPlay? anchor = null;

        foreach (Creature enemy in combatState.GetOpponentsOf(player.Creature))
        {
            if (!enemy.IsAlive) continue;
            foreach (ServantSakuyaMarkPower mark in enemy.GetPowerInstances<ServantSakuyaMarkPower>())
            {
                if (mark.Applier != player.Creature) continue;
                marks.Add((enemy, mark));
                anchor ??= mark.Play;
            }
        }

        if (marks.Count == 0 || anchor == null) return;

        // 整段共用一个 CardPlay：VigorPower 按 ModelSource 过滤，混用会让其余卡牌的伤害丢掉活力
        NTimeStopVfx? vfx = ShouldShowTimeStop(combatState) ? NTimeStopVfx.Create(player) : null;

        try
        {
            if (vfx != null)
            {
                await vfx.ExpandAsync();
                foreach (var (target, mark) in marks)
                {
                    for (int i = 0; i < exhaustedCount; i++)
                    {
                        if (CombatManager.Instance.IsOverOrEnding) return;
                        if (!target.IsAlive) break;

                        // 复用终结技的表现
                        if (player.Character is Silent)
                        {
                            await CreatureCmd.TriggerAnim(player.Creature, "Shiv", 0.1f);
                        }
                        else
                        {
                            await CreatureCmd.TriggerAnim(player.Creature, "Attack", player.Character.AttackAnimDelay / 2);
                        }

                        target.GetVfxContainer()?.AddChildSafely(NShivThrowVfx.Create(player.Creature, target, Colors.Silver));
                    }
                }
            }
        }
        finally
        {
            if (vfx != null)
            {
                await vfx.ReleaseAsync();
            }
            await using AttackContext context = await AttackCommand.CreateContextAsync(combatState, choiceContext, anchor);
            foreach (var (target, mark) in marks)
            {
                // 这一层标记的 Amount 就是那一次指定的伤害，打「消耗数」段
                int damage = mark.Amount;
                for (int i = 0; i < exhaustedCount; i++)
                {
                    if (CombatManager.Instance.IsOverOrEnding) goto end;
                    if (!target.IsAlive) break;

                    //target.GetVfxContainer()?.AddChildSafely(NShivThrowVfx.Create(player.Creature, target, Colors.Silver));
                    target.GetVfxContainer()?.AddChildSafely(NStabVfx.Create(target, facingEnemies: true));
                    NDebugAudioManager.Instance?.Play("blunt_attack.mp3");

                    IEnumerable<DamageResult> results = await CreatureCmd.Damage(
                        choiceContext, target, damage, ValueProp.Move, anchor.Card, anchor);
                    context.AddHit(results);
                }
            }
            end:
            await ConsumeMarksAsync(marks);
        }
    }

    /// <summary>结算完移除这些标记实例。</summary>
    private static async Task ConsumeMarksAsync(List<(Creature Target, ServantSakuyaMarkPower Mark)> marks)
    {
        foreach (var (_, mark) in marks)
        {
            if (mark.Owner.Powers.Contains(mark))
            {
                await PowerCmd.Remove(mark);
            }
        }
    }

    /// <summary>本机玩家本回合也打出过 ServantSakuya 才播时停，其余客户端只保留命中特效与伤害数字。</summary>
    private bool ShouldShowTimeStop(ICombatState combatState)
    {
        Player? me = LocalContext.GetMe(combatState);
        return me != null && CombatManager.Instance.History.CardPlaysFinished.Any(
            e => e.HappenedThisTurn(combatState)
                 && e.CardPlay.Player == me
                 && e.CardPlay.Card is ServantSakuya);
    }
}
