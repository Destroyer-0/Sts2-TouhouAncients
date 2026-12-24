using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.AutoSlay.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using TouhouAncients.Scripts.badges;

namespace TouhouAncients.Scripts.cards;

/// <summary>
/// 全人类的绯想天：3费能力。保留。
/// 打出并消耗所有当前手牌与消耗堆里的牌。
/// 升级后：升级、打出并消耗所有当前手牌与消耗堆里的牌。
/// </summary>
[Pool(typeof(EventCardPool))]
public class AllCreationHisou : TouhouAncientCards
{
    public override string? Author => "竜崎いち";

    private const int energyCost = 3;
    private const CardType type = CardType.Power;
    private const CardRarity rarity = CardRarity.Ancient;
    private const TargetType targetType = TargetType.Self;
    private const bool shouldShowInCardLibrary = true;
    private const float plumHue = 0.933f; // #FF2A7F 的色相

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    //protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Amount", 5m)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(CardKeyword.Exhaust),];


    public AllCreationHisou() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        if (player?.PlayerCombatState == null) return;


        // 快照：记录当前手牌（排除自身）和消耗堆的所有牌
        var handCards = player.PlayerCombatState.Hand.Cards
            .Where(c => c != cardPlay.Card)
            .ToList();

        var exhaustCards = player.PlayerCombatState.ExhaustPile.Cards.ToList();

        var hitNum = 0;
        var allTargetCards = handCards.Concat(exhaustCards).ToList();
        bool shouldUpgrade = cardPlay.Card.IsUpgraded;

        var playerCreature = player.Creature;
        var a = NCombatRoom.Instance?.GetCreatureNode(playerCreature);
        Vector2 vfxSpawnPosition = a.VfxSpawnPosition;

        NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(NFireSmokePuffVfx.Create(playerCreature));
        await Cmd.CustomScaledWait(0.2f, 0.4f);
        VfxCmd.PlayOnCreatureCenter(playerCreature, "vfx/vfx_scream");
        NHyperbeamVfx? nHyperbeamVfx = NHyperbeamVfx.Create(vfxSpawnPosition + new Vector2(0, 100),
            new Vector2(vfxSpawnPosition.X, vfxSpawnPosition.Y - 10));
        if (nHyperbeamVfx != null)
        {
            nHyperbeamVfx.GlobalScale = new Vector2(2, 2);
            ApplyPlumRedToHyperbeam(nHyperbeamVfx);
            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nHyperbeamVfx);
            float scale = 2.8f;
            NGroundFireVfx nGroundFireVfx = NGroundFireVfx.Create(playerCreature);
            if (nGroundFireVfx != null)
            {
                SfxCmd.Play("event:/sfx/characters/attack_fire");
                nGroundFireVfx.Scale = Vector2.One * scale;
                NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nGroundFireVfx);
                ApplyPlumRedColor(nGroundFireVfx);
                scale += 0.2f;
            }

            await Cmd.Wait(0.5f);
        }

        // List<Creature> enumerable = (from c in base.CombatState.GetTeammatesOf(base.Owner.Creature)
        //     where c is { IsAlive: true, IsPlayer: true }
        //     select c).ToList();

        foreach (var targetCard in allTargetCards)
        {
            if (CombatManager.Instance.IsOverOrEnding)
            {
                break;
            }

            if (CombatManager.Instance.IsPlayerReadyToEndTurn(player))
            {
                break;
            }
            
            if (Owner.Creature.IsDead)
            {
                break;
            }
            
            if (shouldUpgrade && targetCard.IsUpgradable)
            {
                CardCmd.Upgrade(targetCard);
            }
            
            targetCard.ExhaustOnNextPlay = true;
            await CardCmd.AutoPlay(choiceContext, targetCard, null);

            // 徽章「全人类都飞上天！」：本次实际打出的张数达标即置位
            if (++hitNum == AllHumansFlyToTheSky.RequiredCards)
            {
                AllHumansFlyToTheSky.Unlock(player);
            }
        }


        // foreach (var card in allTargetCards)
        // {
        //     // 升级后：先升级每张牌
        //     if (shouldUpgrade && card.IsUpgradable)
        //     {
        //         CardCmd.Upgrade(card);
        //     }
        //
        //     // foreach (Creature item in enemies)
        //     // {
        //     //     NHyperbeamImpactVfx nHyperbeamImpactVfx = NHyperbeamImpactVfx.Create(base.Owner.Creature, item);
        //     //     if (nHyperbeamImpactVfx != null)
        //     //     {
        //     //         NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(nHyperbeamImpactVfx);
        //     //     }
        //     // }
        //     // 自动打出
        //     await CardCmd.AutoPlay(new BlockingPlayerChoiceContext(), card, target: null);
        //
        //     // 打出后若牌还存在且不在消耗堆，则消耗它
        //     if (card.Pile != null && card.Pile.Type != PileType.None && !card.HasBeenRemovedFromState)
        //     {
        //         await CardCmd.Exhaust(new BlockingPlayerChoiceContext(), card, skipVisuals: true);
        //     }
        //     //
        //     // hitNum++;
        //     // if (hitNum == base.DynamicVars["Amount"].BaseValue)
        //     // {
        //     //     hitNum = 0;
        //     //     
        //     //     await ApplyOnAllPlayer(x => PowerCmd.Apply<StrengthPower>(x, 1m, playerCreature, this));
        //     //     await ApplyOnAllPlayer(x => PowerCmd.Apply<DexterityPower>(x, 1m, playerCreature, this));
        //     //     await ApplyOnAllPlayer(x => PowerCmd.Apply<FocusPower>(x, 1m, playerCreature, this));
        //     // }
        // }

        // 地火无梅红枚举，AddChild 触发 _Ready 后直接改 shader 参数
        void ApplyPlumRedColor(NGroundFireVfx vfx)
        {
            const string firePath = "MainFire/VfxAdditiveStepFire";
            if (vfx.GetNodeOrNull<Node2D>(firePath) is { } fire)
            {
                if (fire.GetNodeOrNull<Sprite2D>("SteppedFireMix") is { Material: ShaderMaterial mixMat } mix)
                {
                    var mat = (ShaderMaterial)mixMat.Duplicate();
                    mix.Material = mat;
                    mat.SetShaderParameter("OuterColor", new Color("ff2a7f"));
                    mat.SetShaderParameter("InnerColor", new Color("ff7ab0"));
                }
                // 共享资源，先复制再改
                if (fire.GetNodeOrNull<Sprite2D>("SteppedFireAdd") is { Material: ShaderMaterial addMat } add)
                {
                    var mat = (ShaderMaterial)addMat.Duplicate();
                    add.Material = mat;
                    mat.SetShaderParameter("OuterColor", new Color("7a0a3a"));
                }
            }

            var tint = new Color("ff5c9c");
            if (vfx.GetNodeOrNull<GpuParticles2D>("Ember") is { } ember) ember.Modulate = tint;
            if (vfx.GetNodeOrNull<GpuParticles2D>("FlameSprites") is { } flames) flames.Modulate = tint;
        }

        // 光束场景只有蓝系配色：蓝系色相换成梅红，白色核心不动
        static void ApplyPlumRedToHyperbeam(Node root)
        {
            var stack = new Stack<Node>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                Node node = stack.Pop();
                foreach (Node child in node.GetChildren()) stack.Push(child);

                if (node is CanvasItem item)
                {
                    Color tint = ToPlumRed(item.SelfModulate);
                    if (tint != item.SelfModulate) item.SelfModulate = tint;

                    if (item.Material is ShaderMaterial mat && TryBuildPlumLut(mat, out GradientTexture1D lut))
                    {
                        var matCopy = (ShaderMaterial)mat.Duplicate();
                        matCopy.SetShaderParameter("lut", lut);
                        item.Material = matCopy;
                    }
                }

                // 共享材质不能原地改，先复制再换 ramp
                if (node is GpuParticles2D particles && particles.ProcessMaterial is ParticleProcessMaterial procMat)
                {
                    GradientTexture1D? ramp = procMat.ColorRamp is GradientTexture1D r ? ToPlumGradient(r) : null;
                    GradientTexture1D? initRamp = procMat.ColorInitialRamp is GradientTexture1D i ? ToPlumGradient(i) : null;
                    if (ramp != null || initRamp != null)
                    {
                        var procCopy = (ParticleProcessMaterial)procMat.Duplicate();
                        if (ramp != null) procCopy.ColorRamp = ramp;
                        if (initRamp != null) procCopy.ColorInitialRamp = initRamp;
                        particles.ProcessMaterial = procCopy;
                    }
                }
            }
        }

        static Color ToPlumRed(Color c) =>
            c.S < 0.05f || c.H is < 0.45f or > 0.78f ? c : Color.FromHsv(plumHue, c.S, c.V, c.A);

        static GradientTexture1D? ToPlumGradient(GradientTexture1D source)
        {
            if (source.Gradient is not { } gradient) return null;
            Color[] colors = gradient.Colors;
            bool changed = false;
            for (int i = 0; i < colors.Length; i++)
            {
                Color mapped = ToPlumRed(colors[i]);
                changed |= mapped != colors[i];
                colors[i] = mapped;
            }
            if (!changed) return null;
            return new GradientTexture1D
            {
                Gradient = new Gradient
                {
                    Offsets = gradient.Offsets,
                    Colors = colors,
                    InterpolationMode = gradient.InterpolationMode,
                    InterpolationColorSpace = gradient.InterpolationColorSpace,
                },
                Width = source.Width,
                UseHdr = source.UseHdr,
            };
        }

        static bool TryBuildPlumLut(ShaderMaterial mat, out GradientTexture1D lut)
        {
            lut = null!;
            if (mat.Shader is not { } shader) return false;
            if (!shader.GetShaderUniformList().Any(u => u.As<Godot.Collections.Dictionary>()["name"].ToString() == "lut")) return false;
            if (mat.GetShaderParameter("lut").As<GradientTexture1D>() is not { } src) return false;
            if (ToPlumGradient(src) is not { } mapped) return false;
            lut = mapped;
            return true;
        }

        // async Task ApplyOnAllPlayer(Func<Creature, Task> task)
        // {
        //     foreach (Creature item in enumerable)
        //     {
        //         await task(item);
        //     }
        // }
    }
}