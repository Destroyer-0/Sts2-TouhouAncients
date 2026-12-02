using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 提神咖啡：同回合打出至少 {Cards} 张牌后，能量为 0 时获得 {Energy} 能量，每回合一次。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class BitterCoffee : TouhouAncientRelics
{
    private int _cardsPlayedThisTurn;
    private bool _triggeredThisTurn;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3), new EnergyVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.ForEnergy(this)];

    public override bool ShowCounter => CombatManager.Instance.IsInProgress;

    // canonical 实例也会取这个值（图鉴），字段未初始化时固定为 0
    public override int DisplayAmount => base.IsCanonical ? 0 : _cardsPlayedThisTurn;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != base.Owner) return;

        _cardsPlayedThisTurn++;
        InvokeDisplayAmountChanged();

        // 只在打完牌后判定：能量恰好为 0 就回能，每回合最多一次
        if (_triggeredThisTurn) return;
        if (_cardsPlayedThisTurn < base.DynamicVars.Cards.IntValue) return;
        if (base.Owner.PlayerCombatState is not { Energy: 0 }) return;

        _triggeredThisTurn = true;
        base.Status = RelicStatus.Normal;
        Flash();
        await PlayerCmd.GainEnergy(base.DynamicVars.Energy.BaseValue, base.Owner);
    }

    public override Task AfterEnergyReset(Player player)
    {
        if (player != base.Owner) return Task.CompletedTask;

        _cardsPlayedThisTurn = 0;
        _triggeredThisTurn = false;
        base.Status = RelicStatus.Active;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _cardsPlayedThisTurn = 0;
        _triggeredThisTurn = false;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
}