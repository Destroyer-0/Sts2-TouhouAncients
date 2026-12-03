using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;
using TouhouAncients.Scripts.cards;
using TouhouAncients.Scripts.cardTags;
using TouhouAncients.Scripts.CmdUtils;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 第三只眼：战斗开始时，自身获得2层易伤、脆弱。第一次抽牌阶段开始前，预见5。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class TheThirdEye : TouhouAncientRelics
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromCard<SatoriEye>(),
        HoverTipFactory.FromKeyword(TouhouAncientKeywords.TouhouAncientSatoriScry)
    ];

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Creature.Side || Owner.PlayerCombatState == null
            || Owner.PlayerCombatState.TurnNumber > 1 || !participants.Contains(Owner.Creature))
            return;

        // 不能在 BeforeCombatStart 里 TickDownDuration：那会走进 PowerCmd.ModifyAmount 的空 Owner 报错打死回合循环
        var weak = await PowerCmd.Apply<WeakPower>(choiceContext, Owner.Creature, 2m, Owner.Creature, null);
        if (weak != null)
            weak.SkipNextDurationTick = false;
    }

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner || Owner.PlayerCombatState == null || Owner.Creature.CombatState == null || Owner.PlayerCombatState.TurnNumber != 1)
            return;

        Flash();

        // 预见5：查看抽牌堆顶的5张牌，选择任意张置入弃牌堆
        await SatoriScryCmd.SatoriScry(player, 5, choiceContext);
        // 加入觉之眼卡
        await CardPileCmd.AddGeneratedCardsToCombat([base.Owner.Creature.CombatState.CreateCard<SatoriEye>(base.Owner)],
            PileType.Hand, creator: base.Owner);
    }
}