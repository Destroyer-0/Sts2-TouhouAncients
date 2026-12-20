using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 巫女蝴蝶结：受到不高于 8 的未被格挡伤害时，将伤害降低至 1，
/// 并在本场战斗中减少 1 触发阈值，最低降低至 5。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class MikoRibbon : TouhouAncientRelics
{
    private const int _initialThreshold = 8;
    private const int _minThreshold = 5;

    public override bool ShowCounter => DisplayAmount > -1;

    public override int DisplayAmount
    {
        get
        {
            if (!CombatManager.Instance.IsInProgress)
            {
                return -1;
            }

            if (base.IsCanonical)
            {
                return -1;
            }
            return _currentThreshold;
        }
    }

    /// <summary>
    /// 当前触发阈值，每触发一次减少 1，最低降至 5。战斗开始与结束时重置。
    /// </summary>
    private int _currentThreshold = _initialThreshold;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Threshold", _initialThreshold),
        new DynamicVar("MinThreshold", _minThreshold)
    ];

    public override Task BeforeCombatStart()
    {
        _currentThreshold = _initialThreshold;
        InvokeDisplayAmountChanged();
        return base.BeforeCombatStart();
    }

    /// <summary>受到的 HP 损失不高于当前阈值时，将伤害降低至 1。</summary>
    public override decimal ModifyHpLostBeforeOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        if (target != base.Owner?.Creature) return amount;
        if (!CombatManager.Instance.IsInProgress) return amount;
        if (amount < 1) return amount;
        if (props.HasFlag(ValueProp.Unblockable)) return amount;
        if (amount > _currentThreshold) return amount;
        return 1m;
    }

    // 预览/结算会重复调用 ModifyHpLost，改状态只能放这里（照滑溜），否则一次受击减两次阈值
    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != base.Owner?.Creature) return Task.CompletedTask;
        if (!CombatManager.Instance.IsInProgress) return Task.CompletedTask;
        if (result.UnblockedDamage < 1) return Task.CompletedTask;
        if (props.HasFlag(ValueProp.Unblockable)) return Task.CompletedTask;
        if (result.IntendedHpLoss < 1 || result.IntendedHpLoss > _currentThreshold) return Task.CompletedTask;

        Flash();
        if (_currentThreshold > _minThreshold)
        {
            _currentThreshold--;
            InvokeDisplayAmountChanged();
        }
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        _currentThreshold = _initialThreshold;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
}