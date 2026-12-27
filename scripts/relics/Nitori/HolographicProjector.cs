using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BaseLib.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes.Potions;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace TouhouAncients.Scripts.relics;

/// <summary>全息投影仪</summary>
[Pool(typeof(EventRelicPool))]
public class HolographicProjector : TouhouAncientRelics
{
    public const int DigitalSlotCount = 2;

    public override bool HasUponPickupEffect => true;

    private ulong _digitalPotionMask;

    /// <summary>最右侧 2 个药水栏位为数字化专用栏位；其余为普通栏位。</summary>
    [SavedProperty]
    public ulong TouhouAncients_DigitalPotionMask
    {
        get => _digitalPotionMask;
        set
        {
            AssertMutable();
            _digitalPotionMask = value;
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Slots", DigitalSlotCount)
    ];

    public override async Task AfterObtained()
    {
        Flash();
        await PlayerCmd.GainMaxPotionCount(DigitalSlotCount, Owner);

        var randomPotions = PotionFactory.CreateRandomPotionsOutOfCombat(Owner, 1, Owner.PlayerRng.Rewards).ToList();
        if (randomPotions.Count > 0)
        {
            await PotionCmd.TryToProcure(randomPotions[0].ToMutable(), Owner);
        }
    }

    public override async Task AfterPotionDiscarded(PotionModel potion)
    {
        if (potion.Owner != Owner) return;
        if (HolographicProjectorPatches.IsDigitalized(potion)) return;

        Flash();
        for (int i = 0; i < 2; i++)
        {
            var copy = potion.CanonicalInstance.ToMutable();
            HolographicProjectorPatches.MarkDigitalized(copy);
            await PotionCmd.TryToProcure(copy, Owner);
        }
    }

    public static bool IsDigitalOnlySlot(Player player, int slotIndex)
    {
        if (player.GetRelic<HolographicProjector>() == null) return false;
        return slotIndex >= player.MaxPotionCount - DigitalSlotCount && slotIndex < player.MaxPotionCount;
    }

    public bool IsSlotDigitalized(int slotIndex) =>
        slotIndex >= 0 && slotIndex < 64 && ((TouhouAncients_DigitalPotionMask >> slotIndex) & 1UL) != 0;

    public void SetSlotDigitalized(int slotIndex, bool value)
    {
        if (slotIndex < 0 || slotIndex >= 64) return;
        if (value)
            TouhouAncients_DigitalPotionMask |= 1UL << slotIndex;
        else
            TouhouAncients_DigitalPotionMask &= ~(1UL << slotIndex);
    }
}

[HarmonyPatch]
public static class HolographicProjectorPatches
{
    private static readonly Color DigitalTint = new(0.45f, 0.9f, 1f, 1f);
    private static readonly ConditionalWeakTable<PotionModel, StrongBox<bool>> PendingDigital = new();
    private static readonly FieldInfo? SlotsField = AccessTools.Field(typeof(Player), "_potionSlots");

    [ThreadStatic]
    private static bool _procuringDigital;

    public static void MarkDigitalized(PotionModel potion)
    {
        PendingDigital.Remove(potion);
        PendingDigital.Add(potion, new StrongBox<bool>(true));
    }

    public static bool IsDigitalized(PotionModel potion)
    {
        if (PendingDigital.TryGetValue(potion, out var box) && box.Value) return true;
        if (potion.Owner?.GetRelic<HolographicProjector>() is not { } proj) return false;
        var slots = potion.Owner.PotionSlots;
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] == potion)
            {
                return proj.IsSlotDigitalized(i);
            }
        }
        return false;
    }

    [HarmonyPatch(typeof(PotionCmd), nameof(PotionCmd.TryToProcure),
        new[] { typeof(PotionModel), typeof(Player), typeof(int) })]
    [HarmonyPrefix]
    private static void BeforeTryToProcure(PotionModel potion)
    {
        _procuringDigital = PendingDigital.TryGetValue(potion, out var box) && box.Value;
    }

    [HarmonyPatch(typeof(PotionCmd), nameof(PotionCmd.TryToProcure),
        new[] { typeof(PotionModel), typeof(Player), typeof(int) })]
    [HarmonyPostfix]
    private static void AfterTryToProcure()
    {
        _procuringDigital = false;
    }

    [HarmonyPatch(typeof(Player), nameof(Player.HasOpenPotionSlots), MethodType.Getter)]
    [HarmonyPostfix]
    private static void FilterOpenPotionSlots(Player __instance, ref bool __result)
    {
        if (!__result) return;
        if (__instance.GetRelic<HolographicProjector>() == null) return;

        var slots = __instance.PotionSlots;
        if (_procuringDigital)
        {
            __result = slots.Any(p => p == null);
            return;
        }

        int normalCount = Math.Max(0, slots.Count - HolographicProjector.DigitalSlotCount);
        __result = false;
        for (int i = 0; i < normalCount; i++)
        {
            if (slots[i] == null)
            {
                __result = true;
                return;
            }
        }
    }

    [HarmonyPatch(typeof(Player), nameof(Player.AddPotionInternal))]
    [HarmonyPrefix]
    private static void PickSlotForProjector(Player __instance, PotionModel potion, ref int slotIndex, out int __state)
    {
        __state = -1;
        var proj = __instance.GetRelic<HolographicProjector>();
        if (proj == null || slotIndex >= 0) return;

        var slots = __instance.PotionSlots;
        int normalCount = Math.Max(0, slots.Count - HolographicProjector.DigitalSlotCount);
        bool isDigital = PendingDigital.TryGetValue(potion, out var box) && box.Value;

        if (isDigital)
        {
            // 数字化药水优先存入数字化专用栏位，满了再存入普通栏位
            for (int i = normalCount; i < slots.Count; i++)
            {
                if (slots[i] == null)
                {
                    slotIndex = i;
                    __state = i;
                    return;
                }
            }
            for (int i = 0; i < normalCount; i++)
            {
                if (slots[i] == null)
                {
                    slotIndex = i;
                    __state = i;
                    return;
                }
            }
        }
        else
        {
            // 非数字化药水只能存入普通栏位
            for (int i = 0; i < normalCount; i++)
            {
                if (slots[i] == null)
                {
                    slotIndex = i;
                    return;
                }
            }
            slotIndex = -2; // 无可用普通栏位
        }
    }

    [HarmonyPatch(typeof(Player), nameof(Player.AddPotionInternal))]
    [HarmonyPostfix]
    private static void SyncDigitalMaskOnAdd(Player __instance, PotionModel potion, int slotIndex, bool silent, int __state, ref PotionProcureResult __result)
    {
        var proj = __instance.GetRelic<HolographicProjector>();
        if (proj == null) return;

        if (slotIndex == -2)
        {
            __result = new PotionProcureResult
            {
                potion = potion,
                success = false,
                failureReason = PotionProcureFailureReason.TooFull
            };
            return;
        }

        if (__result.success && !silent && slotIndex >= 0)
        {
            bool isDigital = __state >= 0 || (PendingDigital.TryGetValue(potion, out var box) && box.Value);
            proj.SetSlotDigitalized(slotIndex, isDigital);
            PendingDigital.Remove(potion);
        }
    }

    [HarmonyPatch(typeof(Player), "RemovePotionInternal")]
    [HarmonyPrefix]
    private static void SyncDigitalMaskOnRemove(Player __instance, PotionModel potion)
    {
        var proj = __instance.GetRelic<HolographicProjector>();
        if (proj == null || SlotsField?.GetValue(__instance) is not List<PotionModel?> slots) return;

        int idx = slots.IndexOf(potion);
        if (idx >= 0)
        {
            proj.SetSlotDigitalized(idx, false);
        }
    }

    [HarmonyPatch(typeof(PotionModel), nameof(PotionModel.HoverTips), MethodType.Getter)]
    [HarmonyPostfix]
    private static void AddDigitalHoverTip(PotionModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        if (!IsDigitalized(__instance)) return;

        var tip = new HoverTip(
            new LocString("gameplay_ui", "TOUHOUANCIENTS-DIGITAL_POTION.title"),
            new LocString("gameplay_ui", "TOUHOUANCIENTS-DIGITAL_POTION.description"));
        __result = __result.Append(tip);
    }

    [HarmonyPatch(typeof(NPotion), nameof(NPotion._Ready))]
    [HarmonyPostfix]
    private static void TintDigitalPotion(NPotion __instance)
    {
        if (__instance.Model != null && IsDigitalized(__instance.Model))
        {
            __instance.Modulate = DigitalTint;
        }
    }

    [HarmonyPatch(typeof(NPotionContainer), "GrowPotionHolders")]
    [HarmonyPostfix]
    private static void TintDigitalSlots(NPotionContainer __instance)
    {
        var playerField = AccessTools.Field(typeof(NPotionContainer), "_player");
        if (playerField?.GetValue(__instance) is not Player player) return;
        if (player.GetRelic<HolographicProjector>() == null) return;

        var holders = __instance.Holders;
        for (int i = 0; i < holders.Count; i++)
        {
            bool isDigitalSlot = HolographicProjector.IsDigitalOnlySlot(player, i);
            var emptyIcon = holders[i].GetNodeOrNull<TextureRect>("%EmptyIcon");
            if (emptyIcon != null)
            {
                emptyIcon.Modulate = isDigitalSlot ? DigitalTint : Colors.White;
            }
        }
    }
}
