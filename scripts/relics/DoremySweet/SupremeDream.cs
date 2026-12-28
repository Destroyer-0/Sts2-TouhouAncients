using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using TouhouAncients.Scripts.CmdUtils;

namespace TouhouAncients.Scripts.relics.DoremySweet;

/// <summary>至高之梦：进入新幕时提升最大生命，并通过进幕队列弹出药水、金币、卡牌与升级奖励。</summary>
[Pool(typeof(EventRelicPool))]
public class SupremeDream : TouhouAncientRelics
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Potions", 1),
        new GoldVar(50),
        new DynamicVar("MaxHpGain", 5),
        new CardsVar(1),
        new DynamicVar("Upgrades", 1)
    ];

    public override async Task AfterActEntered()
    {
        var player = base.Owner;
        if (player?.Creature == null) return;

        await ActEntryPanelQueue.Run(player, async () =>
        {
            Flash();
            // 提升最大生命
            var maxHpGain = base.DynamicVars["MaxHpGain"].BaseValue;
            if (maxHpGain > 0)
            {
                await CreatureCmd.GainMaxHp(player.Creature, maxHpGain);
            }

            CardCreationOptions options = new CardCreationOptions([Owner.Character.CardPool], CardCreationSource.Other, CardRarityOddsType.RegularEncounter);
            var rewards = new List<Reward>
            {
                new CardReward(options, 3, Owner),
                new GoldReward(base.DynamicVars.Gold.IntValue, base.DynamicVars.Gold.IntValue, base.Owner),
                new PotionReward(PotionFactory.CreateRandomPotionOutOfCombat(player, player.RunState.Rng.CombatPotionGeneration).ToMutable(),player),
                new CardUpgradeReward(base.Owner)
            };

            await RewardsCmd.OfferCustom(base.Owner, rewards);
        });
    }
}
