using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.CardRewardAlternatives;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Entities.Rewards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Saves.Runs;
using TouhouAncients.Scripts.cards;

namespace TouhouAncients.Scripts.relics;

/// <summary>巨像模型</summary>
[Pool(typeof(EventRelicPool))]
public class ColossusModel : TouhouAncientRelics
{
    public const int BaseProjectAlloyCost = 200;
    public const int ProjectAlloyStep = 100;
    public const string ProcessOptionId = "TOUHOUANCIENTS_PROCESS_ALLOY";
    public const string AlloyIconPath = "res://images/sprite/misc/Alloys.png";

    public static Texture2D? AlloyIcon => ResourceLoader.Exists(AlloyIconPath)
        ? ResourceLoader.Load<Texture2D>(AlloyIconPath)
        : null;

    private int _alloy;
    private int _obtainedMask;

    public override bool ShowCounter => true;
    public override int DisplayAmount => _alloy;

    public int BuiltCount => BitOperations.PopCount((uint)TouhouAncients_ObtainedColossiMask);
    public int CurrentProjectCost => BaseProjectAlloyCost + BuiltCount * ProjectAlloyStep;
    public bool CanLaunchProject => _alloy >= CurrentProjectCost && _obtainedMask != 0b1111;

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            int cost = IsMutable ? CurrentProjectCost : BaseProjectAlloyCost;
            var projectDesc = new LocString("rest_site_ui", "OPTION_COLOSSUS_PROJECT.description");
            projectDesc.Add("Cost", cost);
            return
            [
                new HoverTip(
                    new LocString("gameplay_ui", "TOUHOUANCIENTS-COLOSSUS_PROCESS.title"),
                    new LocString("gameplay_ui", "TOUHOUANCIENTS-COLOSSUS_PROCESS.description")),
                new HoverTip(
                    new LocString("gameplay_ui", "TOUHOUANCIENTS-COLOSSUS_ALLOY.title"),
                    new LocString("gameplay_ui", "TOUHOUANCIENTS-COLOSSUS_ALLOY.description"),
                    AlloyIcon),
                new HoverTip(
                    new LocString("rest_site_ui", "OPTION_COLOSSUS_PROJECT.name"),
                    projectDesc),
                HoverTipFactory.FromCard<PlanetaryDevastation>(),
                HoverTipFactory.FromCard<NeutronSweep>(),
                HoverTipFactory.FromCard<GlobalPacifier>(),
                HoverTipFactory.FromCard<DivineDeluge>()
            ];
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Cost", BaseProjectAlloyCost)
    ];

    [SavedProperty]
    public int TouhouAncients_Alloy
    {
        get => _alloy;
        set
        {
            AssertMutable();
            _alloy = value;
            InvokeDisplayAmountChanged();
        }
    }

    [SavedProperty]
    public int TouhouAncients_ObtainedColossiMask
    {
        get => _obtainedMask;
        set
        {
            AssertMutable();
            _obtainedMask = value;
        }
    }

    public void GainAlloy(int amount)
    {
        if (amount <= 0) return;
        TouhouAncients_Alloy += amount;
        Flash();
    }

    public static int GetCardAlloyValue(CardRarity rarity) => rarity switch
    {
        CardRarity.Common => 20,
        CardRarity.Rare => 50,
        CardRarity.Ancient => 70,
        _ => 30
    };

    public override bool TryModifyCardRewardAlternatives(Player player, CardReward cardReward, List<CardRewardAlternative> alternatives)
    {
        if (player != Owner) return false;
        alternatives.Add(new CardRewardAlternative(
            ProcessOptionId,
            () => ProcessCardReward(cardReward),
            PostAlternateCardRewardAction.EndSelectionAndCompleteReward));
        return true;
    }

    private Task ProcessCardReward(CardReward cardReward)
    {
        int total = cardReward.Cards.Sum(c => GetCardAlloyValue(c.Rarity));
        GainAlloy(total);
        return Task.CompletedTask;
    }

    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player != Owner) return false;
        options.Add(new ColossusProjectRestSiteOption(player, this));
        return true;
    }

    public async Task<bool> LaunchColossusProject()
    {
        if (!CanLaunchProject) return false;

        var candidates = new List<(int Bit, CardModel Card)>();
        if ((TouhouAncients_ObtainedColossiMask & (1 << 0)) == 0)
            candidates.Add((0, Owner.RunState.CreateCard(ModelDb.Card<PlanetaryDevastation>(), Owner)));
        if ((TouhouAncients_ObtainedColossiMask & (1 << 1)) == 0)
            candidates.Add((1, Owner.RunState.CreateCard(ModelDb.Card<NeutronSweep>(), Owner)));
        if ((TouhouAncients_ObtainedColossiMask & (1 << 2)) == 0)
            candidates.Add((2, Owner.RunState.CreateCard(ModelDb.Card<GlobalPacifier>(), Owner)));
        if ((TouhouAncients_ObtainedColossiMask & (1 << 3)) == 0)
            candidates.Add((3, Owner.RunState.CreateCard(ModelDb.Card<DivineDeluge>(), Owner)));

        if (candidates.Count == 0) return false;

        var creationResults = candidates.Select(c => new CardCreationResult(c.Card)).ToList();
        var prefs = new CardSelectorPrefs(
            new LocString("gameplay_ui", "TOUHOUANCIENTS-COLOSSUS_PROJECT.selectPrompt"),
            1, 1)
        {
            Cancelable = true
        };

        var picked = (await CardSelectCmd.FromSimpleGridForRewards(
            new BlockingPlayerChoiceContext(),
            creationResults,
            Owner,
            prefs)).FirstOrDefault();

        if (picked == null)
        {
            foreach (var (_, card) in candidates)
            {
                Owner.RunState.RemoveCard(card);
            }
            return false;
        }

        int pickedBit = candidates.First(c => c.Card == picked).Bit;
        foreach (var (_, card) in candidates)
        {
            if (card != picked)
            {
                Owner.RunState.RemoveCard(card);
            }
        }

        int cost = CurrentProjectCost;
        TouhouAncients_Alloy -= cost;
        TouhouAncients_ObtainedColossiMask |= 1 << pickedBit;
        DynamicVars["Cost"].BaseValue = CurrentProjectCost;
        Flash();

        var addResult = await CardPileCmd.Add(picked, PileType.Deck);
        CardCmd.PreviewCardPileAdd(addResult, 2f);
        return true;
    }
}

public class ColossusProjectRestSiteOption(Player owner, ColossusModel relic) : RestSiteOption(owner)
{
    public const string OptionIdValue = "COLOSSUS_PROJECT";

    public override string OptionId => OptionIdValue;
    public override bool IsEnabled => relic.CanLaunchProject;

    public override LocString Description
    {
        get
        {
            var loc = base.Description;
            loc.Add("Cost", relic.CurrentProjectCost);
            return loc;
        }
    }

    public override async Task<bool> OnSelect()
    {
        if (!IsEnabled) return false;
        return await relic.LaunchColossusProject();
    }
}
