using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 天壤梦弓：战斗开始时，对所有敌人造成伤害，
/// 对生命值最高的敌人额外造成2次伤害并给予2层虚弱。
/// </summary>
[Pool(typeof(EventRelicPool))]
public class DreamHeavenBow : TouhouAncientRelics
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Damage", 8),
        new DynamicVar("Weak", 2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>()];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner)
            return;
        if (Owner.Creature.CombatState == null || Owner.PlayerCombatState == null || Owner.PlayerCombatState.TurnNumber != 1)
            return;
        var enemies = Owner.Creature.CombatState.HittableEnemies;
        if (enemies.Count <= 0) return;

        Flash();

        var baseDamage = base.DynamicVars["Damage"].BaseValue;


        // 找到生命值最高的敌人（取所有并列最高 CurrentHp 的敌人）
        var maxHp = enemies.Max(e => e.CurrentHp);
        var highestHpEnemies = enemies.Where(e => e.CurrentHp == maxHp).ToList();

        // 对所有敌人：屏幕下方各射出 1 根箭矢直线向上穿过并造成 1 次伤害
        List<NDreamHeavenBowArrowVfx> upwardArrows = SpawnVolley(enemies, upward: true, isMagenta: false, xOffset: null);
        if (upwardArrows.Count > 0)
        {
            await Task.WhenAll(upwardArrows.Select(a => a.ImpactTask));
        }
        VfxCmd.PlayOnCreatureCenters(enemies, "vfx/vfx_attack_slash");
        await CreatureCmd.Damage(choiceContext, enemies, baseDamage, ValueProp.Unpowered, base.Owner.Creature);

        if (upwardArrows.Count > 0)
        {
            await Task.WhenAll(upwardArrows.Select(a => a.FinishedTask));
        }

        // 对生命值最高的敌人：屏幕上方依次射出 2 根品红箭矢穿过并各造成 1 次伤害
        for (var index = 0; index < 2; index++)
        {
            var aliveTargets = highestHpEnemies.Where(e => e.IsAlive).ToList();
            if (aliveTargets.Count == 0)
                break;

            float xOffset = index == 0 ? 18f : -18f;
            List<NDreamHeavenBowArrowVfx> downwardArrows = SpawnVolley(aliveTargets, upward: false, isMagenta: true, xOffset);
            if (downwardArrows.Count > 0)
            {
                await Task.WhenAll(downwardArrows.Select(a => a.ImpactTask));
            }
            VfxCmd.PlayOnCreatureCenters(aliveTargets, "vfx/vfx_attack_slash");
            await CreatureCmd.Damage(choiceContext, aliveTargets, baseDamage, ValueProp.Unpowered,
                base.Owner.Creature);

            if (index == 0 && downwardArrows.Count > 0)
            {
                await Task.WhenAll(downwardArrows.Select(a => a.FinishedTask));
            }
        }

        await PowerCmd.Apply<WeakPower>(choiceContext, highestHpEnemies, base.DynamicVars["Weak"].BaseValue,
            base.Owner.Creature, null);
    }

    private static List<NDreamHeavenBowArrowVfx> SpawnVolley(
        IEnumerable<Creature> targets, bool upward, bool isMagenta, float? xOffset)
    {
        List<NDreamHeavenBowArrowVfx> arrows = new();
        Control? container = NCombatRoom.Instance?.CombatVfxContainer;
        if (container == null)
            return arrows;

        bool firstSfx = true;
        foreach (Creature target in targets)
        {
            if (target.GetCreatureNode() is not { } node)
                continue;

            float dx = xOffset ?? Rng.Chaotic.NextFloat(-14f, 14f);
            Vector2 pos = new(node.VfxSpawnPosition.X + dx, node.VfxSpawnPosition.Y);
            NDreamHeavenBowArrowVfx? arrow = NDreamHeavenBowArrowVfx.SpawnVertical(
                container, pos, upward, isMagenta, playSfx: firstSfx);
            if (arrow == null)
                continue;

            firstSfx = false;
            arrows.Add(arrow);
        }

        return arrows;
    }
}