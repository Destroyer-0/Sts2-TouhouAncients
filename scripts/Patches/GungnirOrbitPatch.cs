using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.Patches;

/// <summary>统一协调同一玩家下君王之剑与冈格尼尔的共享轨道相位分布。</summary>
internal static class GungnirOrbitCoordinator
{
    public static void Redistribute(NCreature? creatureNode, Node? excluding = null)
    {
        if (creatureNode == null || !GodotObject.IsInstanceValid(creatureNode))
            return;

        List<Node> orbiters = [];
        foreach (Node child in creatureNode.GetChildren())
        {
            if (child == excluding || !GodotObject.IsInstanceValid(child) || child.IsQueuedForDeletion())
                continue;

            if (child is NSovereignBladeVfx || (child is NGungnirSpearVfx spear && !spear.IsRemoving))
            {
                orbiters.Add(child);
            }
        }

        int count = orbiters.Count;
        if (count == 0)
            return;

        // 保留首个现有环绕物当前相位，避免新增或移除时全部突然跳位
        double anchor = GetOrbitProgress(orbiters[0]) % 1.0;
        if (anchor < 0.0)
            anchor += 1.0;

        for (int i = 0; i < count; i++)
        {
            SetOrbitProgress(orbiters[i], (anchor + (double)i / count) % 1.0);
        }
    }

    private static double GetOrbitProgress(Node node) => node switch
    {
        NSovereignBladeVfx blade => blade.OrbitProgress,
        NGungnirSpearVfx spear => spear.OrbitProgress,
        _ => 0.0,
    };

    private static void SetOrbitProgress(Node node, double value)
    {
        switch (node)
        {
            case NSovereignBladeVfx blade:
                blade.OrbitProgress = value;
                break;
            case NGungnirSpearVfx spear:
                spear.OrbitProgress = value;
                break;
        }
    }
}

[HarmonyPatch(typeof(ForgeCmd), nameof(ForgeCmd.PlayCombatRoomForgeVfx))]
internal static class SovereignBladeForgeOrbitPatch
{
    [HarmonyPrefix]
    private static void Prefix(Player player, CardModel card, out bool __state)
    {
        __state = SovereignBlade.GetVfxNode(player, card) == null;
    }

    [HarmonyPostfix]
    private static void Postfix(Player player, bool __state)
    {
        if (!__state)
            return;

        NCreature? creatureNode = NCombatRoom.Instance?.GetCreatureNode(player.Creature);
        GungnirOrbitCoordinator.Redistribute(creatureNode);
    }
}

[HarmonyPatch(typeof(NSovereignBladeVfx), nameof(NSovereignBladeVfx.RemoveSovereignBlade))]
internal static class SovereignBladeRemoveOrbitPatch
{
    [HarmonyPostfix]
    private static void Postfix(NSovereignBladeVfx __instance)
    {
        if (__instance.GetParent() is NCreature parentCreature)
        {
            GungnirOrbitCoordinator.Redistribute(parentCreature, excluding: __instance);
        }
    }
}
