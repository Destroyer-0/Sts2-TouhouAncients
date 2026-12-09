using System.Collections.Generic;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace TouhouAncients.Scripts.relics.Akyuu;

/// <summary>
/// 精装封皮：下 4 张在非战斗房间中获得的卡牌自动升级。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class HardcoverBinding : TouhouAncientRelics
{
    private const int MaxCards = 4;

    private int _timesUsed;

    public override bool IsUsedUp => TimesUsed >= MaxCards;
    public override bool ShowCounter => !IsUsedUp;
    public override int DisplayAmount => MaxCards - TimesUsed;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Cards", MaxCards)];

    [SavedProperty]
    public int TimesUsed
    {
        get => _timesUsed;
        set
        {
            AssertMutable();
            _timesUsed = value;
            base.DynamicVars["Cards"].BaseValue = MaxCards - _timesUsed;
            InvokeDisplayAmountChanged();
            CheckIfUsedUp();
        }
    }

    /// <summary>返回升级副本，原卡不动；该钩子只在真正入牌组时调一次，故就地扣次数。</summary>
    public override bool TryModifyCardBeingAddedToDeck(CardModel card, out CardModel? newCard)
    {
        newCard = null;
        if (card.Owner != base.Owner) return false;
        if (IsUsedUp) return false;
        if (!card.IsUpgradable || card.IsUpgraded) return false;
        if (base.Owner.RunState.CurrentRoom is CombatRoom) return false;

        newCard = base.Owner.RunState.CloneCard(card);
        CardCmd.Upgrade(newCard, CardPreviewStyle.None);
        TimesUsed++;
        Flash();
        return true;
    }

    private void CheckIfUsedUp()
    {
        if (IsUsedUp) base.Status = RelicStatus.Disabled;
    }
}
