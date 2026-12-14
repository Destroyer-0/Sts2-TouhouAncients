using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.relics;

[Pool(typeof(EventRelicPool))]
public class SkyHat : TouhouAncientRelics
{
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

            return AccumulatedBlock;
        }
    }

    private int _accumulatedBlock = 0;
    private bool _isGenerating;

    public int AccumulatedBlock
    {
        get => _accumulatedBlock;
        set
        {
            AssertMutable();
            _accumulatedBlock = value;
            InvokeDisplayAmountChanged();
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("BlockPerIntangible", 23m), new CardsVar(1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromCardWithCardHoverTips<Soul>(true);

    public override Task BeforeCombatStart()
    {
        AccumulatedBlock = 0;
        return Task.CompletedTask;
    }

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props,
        CardModel? cardSource)
    {
        if (creature != base.Owner.Creature) return;
        if (creature.CombatState == null) return;
        // 生成牌会经创世之柱等效果回灌格挡，重入即死循环
        if (_isGenerating) return;

        var threshold = (int)base.DynamicVars["BlockPerIntangible"].BaseValue;
        if (threshold <= 0) return;

        AccumulatedBlock += (int)amount;
        var triggers = AccumulatedBlock / threshold;
        if (triggers <= 0) return;
        AccumulatedBlock -= triggers * threshold;

        var cardsPerTrigger = (int)base.DynamicVars.Cards.BaseValue;
        _isGenerating = true;
        try
        {
            for (int i = 0; i < triggers; i++)
            {
                Flash();
                for (int j = 0; j < cardsPerTrigger; j++)
                {
                    CardModel card = creature.CombatState.CreateCard(ModelDb.Card<Soul>(), base.Owner);
                    CardCmd.Upgrade(card);
                    CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw,
                        creator: base.Owner, CardPilePosition.Random));
                }
            }
        }
        finally
        {
            _isGenerating = false;
        }
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        AccumulatedBlock = 0;
        return Task.CompletedTask;
    }
}