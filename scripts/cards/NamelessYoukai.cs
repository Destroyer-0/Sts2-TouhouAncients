using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Audio;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using MegaCrit.Sts2.Core.TestSupport;
using TouhouAncients.Scripts.monsters;
using TouhouAncients.Scripts.powers;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.cards;

/// <summary>
/// 未名妖魔：1c（升级后0c）技能 保留。
/// 将任意张手牌变化为稀有度相同的其他颜色的牌（升级后：已升级的其他颜色的牌）。
/// 本回合内，打出与上一张打出的牌颜色不同的牌时，获得1能量并在本回合获得1（升级后2）点力量。
/// （颜色指卡牌池，随机颜色即随机角色卡池中的牌）
/// </summary>
[Pool(typeof(EventCardPool))]
public class NamelessYoukai : TouhouAncientCards
{
    public override string? Author => "茶葉馬場ば";

    private const int energyCost = 1;
    private const CardType type = CardType.Skill;
    private const CardRarity rarity = CardRarity.Ancient;
    private const TargetType targetType = TargetType.None;
    private const bool shouldShowInCardLibrary = true;

    private readonly ModSound _sfxWarp = new("res://debug_audio/sfx/se_warp_n.wav");

    private readonly ModSound _sfxUfo = new("res://debug_audio/sfx/se_ufo.wav");

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Transform),
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Power", 2m),
        new EnergyVar(1)
    ];

    public NamelessYoukai() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    // 跳过默认施法前摇，打出后立刻进入黑雾故障变身
    protected override bool AutoTriggerAnim => false;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        if (player.Creature.CombatState == null) return;

        // 打出立刻启动扭曲变身（本机额外闪过屏幕边缘花屏），并在玩家持有 UFO 宠物时点亮其对应颜色光芒
        if (LocalContext.IsMe(player))
        {
            NNamelessYoukaiEdgeGlitchVfx.Play();
            _sfxWarp.Play();
        }
        NNamelessYoukaiMorphVfx? morphVfx = NNamelessYoukaiMorphVfx.Start(player.Creature);
        List<UfoPetVisuals> ufoVisuals = StartUfoPetGlow(player);
        if (morphVfx != null && ufoVisuals.Count > 0)
        {
            morphVfx.HostVisualRestored += fadeSeconds =>
            {
                foreach (UfoPetVisuals ufo in ufoVisuals)
                {
                    if (GodotObject.IsInstanceValid(ufo))
                    {
                        ufo.StartFadeOut(fadeSeconds);
                    }
                }
            };
        }

        List<CardModel> selected;
        try
        {
            selected = (await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(base.SelectionScreenPrompt, 0, int.MaxValue),
                context: choiceContext,
                player: player,
                filter: card => card.IsTransformable,
                source: this)).ToList();
        }
        finally
        {
            morphVfx?.Release();
            if (morphVfx == null)
            {
                foreach (UfoPetVisuals ufo in ufoVisuals)
                {
                    if (GodotObject.IsInstanceValid(ufo))
                    {
                        ufo.ReleaseGlow();
                    }
                }
            }
        }

        // 选牌界面关闭即响（取消/未选也响）
        if (LocalContext.IsMe(player))
        {
            _sfxUfo.Play();
        }

        // 将每张选中的牌变化为相同稀有度的随机颜色的牌（升级后变化为已升级的牌）
        var rng = player.RunState.Rng.CombatCardGeneration;
        List<CardTransformation> transformations = new();
        foreach (var card in selected)
        {
            var options = GetSameRarityColoredCards(card, player);
            if (options.Count == 0) continue;
            var replacement = card.CardScope!.CreateCard(rng.NextItem(options)!, player);
            if (IsUpgraded && replacement.IsUpgradable)
            {
                CardCmd.Upgrade(replacement);
            }

            transformations.Add(new CardTransformation(card, replacement));
        }

        if (transformations.Count > 0)
        {
            await CardCmd.Transform(transformations, null);
        }

        // 施加 Power（参照原版独白 Monologue）：本回合打出与上一张颜色不同的牌时，获得1能量与本回合力量
        NamelessYoukaiPower? power = await PowerCmd.Apply<NamelessYoukaiPower>(choiceContext, player.Creature, 1m, player.Creature, this);
        if (power != null)
        {
            power.DynamicVars.Strength.BaseValue = base.DynamicVars["Power"].BaseValue;
            // 把未名妖魔自身作为初始"上一张牌"：之后打出的第一张牌即可与之比较颜色
            power.SetInitialPreviousCard(this);
        }
    }

    /// <summary>
    /// 收集所有角色卡池（颜色）中与指定牌稀有度相同的可选牌，排除原卡所在的卡池（颜色）。
    /// </summary>
    private List<CardModel> GetSameRarityColoredCards(CardModel card, Player player)
    {
        List<CardPoolModel> list1 = this.Owner.UnlockState.CardPools.ToList();
        if (list1.Count > 1)
        {
            list1.Remove(this.Owner.Character.CardPool);
        }

        return list1.SelectMany(pool => pool.GetUnlockedCards(this.Owner.UnlockState, this.Owner.RunState.CardMultiplayerConstraint))
            .Where(c =>
            {
                if (c is { IsBasicStrikeOrDefend: false } and { ShouldShowInCardLibrary: true, CanBeGeneratedInCombat: true } && (!c.Tags.Contains(CardTag.OstyAttack) || this.Owner.IsOstyAlive))
                {
                    if (c is Dualcast)
                    {
                        PlayerCombatState playerCombatState = this.Owner.PlayerCombatState;
                        if (playerCombatState == null || playerCombatState.OrbQueue.Orbs.Count <= 0)
                        {
                            return false;
                        }
                    }

                    int baseStarCost = c.BaseStarCost;
                    PlayerCombatState playerCombatState2 = this.Owner.PlayerCombatState;
                    return baseStarCost <= ((playerCombatState2 != null) ? new int?(playerCombatState2.Stars) : null);
                }

                return false;
            })
            .Where(c => c.Rarity == card.Rarity && c.Id != card.Id && c.CanBeGeneratedInCombat)
            .OrderBy(c => c.Id)
            .ToList();

    }

    private List<UfoPetVisuals> StartUfoPetGlow(Player player)
    {
        var active = new List<UfoPetVisuals>();
        if (TestMode.IsOn || SaveManager.Instance.PrefsSave.FastMode == FastModeType.Instant)
        {
            return active;
        }

        IReadOnlyList<Creature>? pets = player.PlayerCombatState?.Pets;
        if (pets == null)
        {
            return active;
        }

        foreach (Creature pet in pets)
        {
            if (!pet.IsAlive || pet.Monster is not UfoPetMonster)
            {
                continue;
            }

            NCreature? petNode = NCombatRoom.Instance?.GetCreatureNode(pet) ?? pet.GetCreatureNode();
            if (petNode != null
                && GodotObject.IsInstanceValid(petNode)
                && petNode.Visuals is UfoPetVisuals visuals
                && GodotObject.IsInstanceValid(visuals))
            {
                visuals.StartGlow();
                active.Add(visuals);
            }
        }

        return active;
    }
}