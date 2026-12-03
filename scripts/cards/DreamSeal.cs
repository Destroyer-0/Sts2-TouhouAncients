using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.powers;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.cards;

/// <summary>
/// 梦想封印：1费，对所有敌人造成2(升级后3)点伤害6次。
/// 若其意图为攻击，给予1层易伤并使其在本回合失去8(升级后10)点力量。
/// 意图检测参考：GoForTheEyes。
/// </summary>
[Pool(typeof(EventCardPool))]
public class DreamSeal : TouhouAncientCards
{
    public override string? Author => "久蒼穹";
    
    private const int energyCost = 1;
    private const CardType type = CardType.Attack;
    private const CardRarity rarity = CardRarity.Ancient;
    private const TargetType targetType = TargetType.AllEnemies;
    private const bool shouldShowInCardLibrary = true;

    private const int HitCount = 6;

    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (base.CombatState == null)
            {
                return false;
            }

            return base.CombatState.HittableEnemies.Any((Creature e) => e.Monster?.IntendsToAttack ?? false);
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(2m, ValueProp.Move),
        new DynamicVar("StrengthLoss", 6m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    public DreamSeal() : base(energyCost, type, rarity, targetType, shouldShowInCardLibrary)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var creature = base.Owner.Creature;

        // 起手施法，随后召出六色光球环绕
        await CreatureCmd.TriggerAnim(creature, "Cast", base.Owner.Character.CastAnimDelay);

        // 齐射瞬间播攻击动画（铁甲战士为重击），每段伤害与对应光球落地同步
        NReimuOrbBarrageVfx? barrage = SpawnOrbBarrage(creature);
        if (barrage != null)
        {
            barrage.VolleyStarting = () => TaskHelper.RunSafely(
                CreatureCmd.TriggerAnim(creature, "Attack", base.Owner.Character.AttackAnimDelay));
        }

        Task? vfxTask = barrage?.PlayAsync();

        int hitIndex = 0;

        var attack = DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .WithHitCount(HitCount)
            .FromCard(this,cardPlay)
            .TargetingAllOpponents(base.CombatState)
            .WithHitFx("vfx/vfx_attack_blunt", "event:/sfx/enemy/enemy_attacks/terror_eel/terror_eel_attack_multi")
            .SpawningHitVfxOnEachCreature();
        if (barrage != null)
        {
            // 动画已由齐射回调播放，避免首段命中时重复
            attack = attack.WithNoAttackerAnim();
        }

        // 1. 6次伤害（对所有敌人）
        await attack
            .BeforeDamage(async () =>
            {
                if (barrage != null)
                {
                    await barrage.WaitOrbLandedAsync(hitIndex++);
                }
            })
            .Execute(choiceContext);

        if (vfxTask != null)
        {
            await vfxTask;
        }

        // 2. 对每个意图为攻击的敌人附加易伤+临时减力量
        decimal strengthLoss = base.DynamicVars["StrengthLoss"].BaseValue;
        var enemies = base.CombatState.HittableEnemies.ToList();

        foreach (var enemy in enemies)
        {
            if (enemy.Monster?.IntendsToAttack ?? false)
            {
                await PowerCmd.Apply<DreamSealStrengthDownPower>(choiceContext, enemy, strengthLoss, creature, this);
                await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, 1m, creature, this);
            }
        }
    }

    /// <summary>
    /// 复用灵梦「梦想天生」的六色光球：绕本体旋转后沿正弦弧线飞向敌群中心，
    /// 落点按敌群宽度横向散布并带小幅纵向偏移，六球错开落地形成雨点式 AOE。
    /// 无战斗节点时返回 null，伤害照常结算。
    /// </summary>
    private NReimuOrbBarrageVfx? SpawnOrbBarrage(Creature owner)
    {
        Control? container = NCombatRoom.Instance?.CombatVfxContainer;
        NCreature? sourceNode = NCombatRoom.Instance?.GetCreatureNode(owner);
        if (container == null || sourceNode == null)
        {
            return null;
        }

        List<Vector2> centers = new();
        foreach (Creature enemy in base.CombatState.HittableEnemies)
        {
            if (NCombatRoom.Instance?.GetCreatureNode(enemy) is { } node)
            {
                centers.Add(node.VfxSpawnPosition);
            }
        }

        if (centers.Count == 0)
        {
            return null;
        }

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minY = float.MaxValue;
        float maxY = float.MinValue;
        Vector2 target = Vector2.Zero;
        foreach (Vector2 center in centers)
        {
            target += center;
            minX = Mathf.Min(minX, center.X);
            maxX = Mathf.Max(maxX, center.X);
            minY = Mathf.Min(minY, center.Y);
            maxY = Mathf.Max(maxY, center.Y);
        }

        target /= centers.Count;

        Vector2 source = sourceNode.VfxSpawnPosition;
        float spreadX = Mathf.Clamp((maxX - minX) * 0.45f, 60f, 220f);
        float spreadY = Mathf.Clamp((maxY - minY) * 0.45f, 20f, 70f);
        float curve = Mathf.Clamp(source.DistanceTo(target) * 0.2f, 40f, 160f);

        NReimuOrbBarrageVfx? vfx = NReimuOrbBarrageVfx.Create(
            source, target, spreadX, spreadY, curve, staggerSeconds: 0.07f, orbitSeconds: 1f);
        if (vfx == null)
        {
            return null;
        }

        container.AddChildSafely(vfx);
        return vfx;
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
        base.DynamicVars["StrengthLoss"].UpgradeValueBy(2m);
    }
}