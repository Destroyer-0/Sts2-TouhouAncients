using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Audio;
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
    private static readonly ModSound TimeStopSfx = new("res://debug_audio/sfx/STS_SFX_TimeWarp_v2.ogg");

    private static readonly ModSound TimeResumeSfx = new("res://debug_audio/sfx/sakuyaTick.mp3");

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
                TimeStopSfx.Play(volumeMult: 0.8f);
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
                            await CreatureCmd.TriggerAnim(player.Creature, "Shiv", 0.2f);
                        }
                        else
                        {
                            await CreatureCmd.TriggerAnim(player.Creature, "Attack", player.Character.AttackAnimDelay);
                        }

                        target.GetVfxContainer()?.AddChildSafely(NShivThrowVfx.Create(player.Creature, target, Colors.Silver));
                    }

                    await Cmd.CustomScaledWait(0.1f, 0.15f);
                }
            }
        }
        finally
        {
            if (vfx != null)
            {
                TimeResumeSfx.Play(volumeMult: 1f);
                await vfx.ReleaseAsync();
            }
            await using AttackContext context = await AttackCommand.CreateContextAsync(combatState, choiceContext, anchor);

            // 命中特效一次性铺满，再接伤害结算，观感贴近 AoE
            foreach (var (target, _) in marks)
            {
                if (!target.IsAlive) continue;
                for (int i = 0; i < exhaustedCount; i++)
                {
                    target.GetVfxContainer()?.AddChildSafely(NStabVfx.Create(target, facingEnemies: true));
                }
            }

            // 外层按段、内层按同伤害分组：同组目标一次调用同时出伤害和音效，观感等同 AoE
            for (int i = 0; i < exhaustedCount; i++)
            {
                bool anyHit = false;
                foreach (var group in marks.Where(m => m.Target.IsAlive).GroupBy(m => m.Mark.Amount))
                {
                    if (CombatManager.Instance.IsOverOrEnding || !player.Creature.IsAlive) goto end;

                    List<Creature> targets = group.Select(m => m.Target).ToList();
                    if (targets.Count == 0) continue;

                    NDebugAudioManager.Instance?.Play("blunt_attack.mp3");

                    IEnumerable<DamageResult> results = await CreatureCmd.Damage(
                        choiceContext, targets, group.Key, ValueProp.Move, player.Creature, anchor.Card, anchor);
                    context.AddHit(results);
                    anyHit = true;
                }
                if (!anyHit) break;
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
