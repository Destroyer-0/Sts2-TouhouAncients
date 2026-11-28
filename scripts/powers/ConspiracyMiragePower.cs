using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using TouhouAncients.Scripts.Afflictions;

namespace TouhouAncients.Scripts.powers;

/// <summary>
/// 「蜃影」：存在期间该玩家所有攻击牌与技能牌都被侵蚀为「阴谋」，回合结束时移除并解除侵蚀。
/// 实现照原版「缠身」（<c>TangledPower</c>）：施加时批量侵蚀、中途入战的牌补挂、离场时清干净。
/// </summary>
public sealed class ConspiracyMiragePower : TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromAffliction<Conspiracy>();

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        foreach (CardModel card in GetCandidates())
        {
            await CardCmd.Afflict<Conspiracy>(card, 1m);
        }
    }

    /// <summary>回合中途加入战斗的攻击/技能牌也要挂上，否则效果可以被生成牌绕过。</summary>
    public override async Task AfterCardEnteredCombat(CardModel card)
    {
        if (card.Owner != base.Owner.Player) return;
        if (card.Affliction != null) return;
        if (card.Type is not (CardType.Attack or CardType.Skill)) return;

        await CardCmd.Afflict<Conspiracy>(card, 1m);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(base.Owner)) return;
        await PowerCmd.Remove(this);
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        if (oldOwner.Player?.PlayerCombatState == null) return Task.CompletedTask;

        foreach (CardModel card in oldOwner.Player.PlayerCombatState.AllCards.ToList())
        {
            if (card.Affliction is Conspiracy)
            {
                CardCmd.ClearAffliction(card);
            }
        }

        return Task.CompletedTask;
    }

    private List<CardModel> GetCandidates() =>
        base.Owner.Player?.PlayerCombatState?.AllCards
            .Where(card => card.Affliction == null
                && card.Type is CardType.Attack or CardType.Skill)
            .ToList()
        ?? [];
}

