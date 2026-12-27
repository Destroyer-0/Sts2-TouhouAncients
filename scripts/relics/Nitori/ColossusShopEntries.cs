using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Rooms;

namespace TouhouAncients.Scripts.relics;

public sealed class MerchantAlloyEntry : MerchantEntry
{
    private readonly ColossusModel _relic;
    private bool _sold;

    public int AlloyAmount { get; }
    public override bool IsStocked => !_sold;

    public MerchantAlloyEntry(Player player, ColossusModel relic) : base(player)
    {
        _relic = relic;
        _cost = player.PlayerRng.Shops.NextInt(50, 101);
        AlloyAmount = player.PlayerRng.Shops.NextInt(100, 151);
    }

    public override void CalcCost()
    {
        // 售价在构造时已按 50~100 随机确定
    }

    protected override async Task<(bool, int)> OnTryPurchaseInternal(MerchantInventory? inventory, bool ignoreCost)
    {
        if (_sold) return (false, 0);

        if (!ignoreCost)
        {
            await PlayerCmd.LoseGold(Cost, _player, GoldLossType.Spent);
        }

        _relic.GainAlloy(AlloyAmount);
        _sold = true;
        return (true, ignoreCost ? 0 : Cost);
    }

    protected override void ClearAfterPurchase() => _sold = true;

    protected override void RestockAfterPurchase(MerchantInventory? inventory)
    {
    }
}

public sealed class MerchantColossusProjectEntry : MerchantEntry
{
    private readonly ColossusModel _relic;

    public ColossusModel Relic => _relic;
    public override bool IsStocked =>
        _player.RunState.CurrentRoom is MerchantRoom && _relic.CanLaunchProject;

    public MerchantColossusProjectEntry(Player player, ColossusModel relic) : base(player)
    {
        _relic = relic;
        _cost = 0;
    }

    public override void CalcCost() => _cost = 0;

    protected override async Task<(bool, int)> OnTryPurchaseInternal(MerchantInventory? inventory, bool ignoreCost)
    {
        bool ok = await _relic.LaunchColossusProject();
        return (ok, 0);
    }

    protected override void ClearAfterPurchase()
    {
    }

    protected override void RestockAfterPurchase(MerchantInventory? inventory)
    {
    }
}

public partial class NMerchantColossusSlot : NMerchantSlot
{
    private Sprite2D _visual = null!;
    private MegaLabel _label = null!;
    private MerchantEntry _entry = null!;
    private Func<HoverTip>? _hoverTipFactory;

    public override MerchantEntry Entry => _entry;
    protected override CanvasItem Visual => _visual;

    public static NMerchantColossusSlot Create(NMerchantCardRemoval template, Texture2D? icon)
    {
        var slot = new NMerchantColossusSlot
        {
            CustomMinimumSize = template.CustomMinimumSize,
            Size = template.Size,
            Scale = template.Scale,
            PivotOffset = template.PivotOffset,
            FocusMode = template.FocusMode,
            MouseFilter = template.MouseFilter
        };

        var visual = new Sprite2D
        {
            Name = "Visual",
            UniqueNameInOwner = true,
            Texture = icon,
            Position = new Vector2(40f, 32f),
            Scale = new Vector2(0.85f, 0.85f)
        };
        slot.AddChild(visual);
        visual.Owner = slot;

        var cost = new Control
        {
            Name = "Cost",
            Position = new Vector2(0f, 65f),
            Size = new Vector2(80f, 32f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        slot.AddChild(cost);
        cost.Owner = slot;

        var label = new MegaLabel
        {
            Name = "CostLabel",
            UniqueNameInOwner = true,
            Size = cost.Size,
            MouseFilter = MouseFilterEnum.Ignore
        };
        cost.AddChild(label);
        label.Owner = slot;

        var hitbox = new NClickableControl
        {
            Name = "Hitbox",
            UniqueNameInOwner = true,
            Size = template.Size,
            MouseFilter = MouseFilterEnum.Stop,
            FocusMode = FocusModeEnum.None
        };
        slot.AddChild(hitbox);
        hitbox.Owner = slot;

        return slot;
    }

    public override void _Ready()
    {
        ConnectSignals();
        _visual = GetNode<Sprite2D>("%Visual");
        _label = GetNode<MegaLabel>("%CostLabel");
    }

    public void Bind(MerchantEntry entry, Func<HoverTip> hoverTipFactory)
    {
        _entry = entry;
        _hoverTipFactory = hoverTipFactory;
        _entry.EntryUpdated += UpdateVisual;
        _entry.PurchaseFailed += OnPurchaseFailed;
        _entry.PurchaseCompleted += OnPurchased;
        UpdateVisual();
    }

    protected override void UpdateVisual()
    {
        base.UpdateVisual();
        bool stocked = _entry.IsStocked;
        Visible = stocked;
        MouseFilter = stocked ? MouseFilterEnum.Stop : MouseFilterEnum.Ignore;
        if (!stocked)
        {
            ClearHoverTip();
            return;
        }
        _costLabel.SetTextAutoSize(_entry.Cost.ToString());
        _costLabel.Modulate = _entry.EnoughGold ? StsColors.cream : StsColors.red;
    }

    private void OnPurchased(PurchaseStatus _, MerchantEntry __)
    {
        TriggerMerchantHandToPointHere();
        UpdateVisual();
    }

    protected override void CreateHoverTip()
    {
        if (_hoverTipFactory == null) return;
        NHoverTipSet? set = NHoverTipSet.CreateAndShow(this, _hoverTipFactory());
        set?.SetGlobalPosition(GlobalPosition);
        if (set != null)
        {
            bool right = GlobalPosition.X > GetViewport().GetVisibleRect().Size.X * 0.5f;
            set.SetAlignment(GetHoveredHitboxGlobalRect(), right ? HoverTipAlignment.Left : HoverTipAlignment.Right);
        }
    }

    public override void _ExitTree()
    {
        base._ExitTree();
        if (IsInitialized && _entry != null)
        {
            _entry.EntryUpdated -= UpdateVisual;
            _entry.PurchaseFailed -= OnPurchaseFailed;
            _entry.PurchaseCompleted -= OnPurchased;
        }
    }
}

[HarmonyPatch]
public static class ColossusShopPatches
{
    private static readonly ConditionalWeakTable<MerchantInventory, MerchantAlloyEntry> AlloyEntries = new();
    private static readonly ConditionalWeakTable<MerchantInventory, MerchantColossusProjectEntry> ProjectEntries = new();
    private static readonly ConditionalWeakTable<NMerchantInventory, List<NMerchantColossusSlot>> ExtraSlots = new();

    [HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.CreateForNormalMerchant))]
    [HarmonyPostfix]
    private static void AfterCreateForNormalMerchant(Player player, MerchantInventory __result)
    {
        var relic = player.GetRelic<ColossusModel>();
        if (relic == null) return;

        var potionListField = AccessTools.Field(typeof(MerchantInventory), "_potionEntries");
        if (potionListField?.GetValue(__result) is List<MerchantPotionEntry> potions && potions.Count > 0)
        {
            var removed = potions[^1];
            potions.RemoveAt(potions.Count - 1);

            var alloy = new MerchantAlloyEntry(player, relic) { Id = removed.Id };
            alloy.PurchaseCompleted += (_, _) =>
            {
                foreach (var e in __result.AllEntries) e.OnMerchantInventoryUpdated();
            };
            AlloyEntries.Add(__result, alloy);
        }

        var project = new MerchantColossusProjectEntry(player, relic)
        {
            Id = (uint)__result.AllEntries.Count
        };
        project.PurchaseCompleted += (_, _) =>
        {
            foreach (var e in __result.AllEntries) e.OnMerchantInventoryUpdated();
        };
        ProjectEntries.Add(__result, project);
    }

    [HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.AllEntries), MethodType.Getter)]
    [HarmonyPostfix]
    private static void IncludeColossusEntries(MerchantInventory __instance, ref List<MerchantEntry> __result)
    {
        if (AlloyEntries.TryGetValue(__instance, out var alloy))
        {
            __result.Add(alloy);
        }
        if (ProjectEntries.TryGetValue(__instance, out var project))
        {
            __result.Add(project);
        }
    }

    [HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.Initialize))]
    [HarmonyPostfix]
    private static void AfterInventoryInitialize(NMerchantInventory __instance)
    {
        var inv = __instance.Inventory;
        if (inv == null) return;
        var cardRemoval = __instance.GetNodeOrNull<NMerchantCardRemoval>("%MerchantCardRemoval");
        var slotsContainer = __instance.GetNodeOrNull<Control>("%SlotsContainer");
        var potionContainer = __instance.GetNodeOrNull<Control>("%Potions");
        if (cardRemoval == null || slotsContainer == null) return;

        var relic = inv.Player?.GetRelic<ColossusModel>();
        if (relic == null) return;

        var created = new List<NMerchantColossusSlot>();

        if (AlloyEntries.TryGetValue(inv, out var alloy))
        {
            var slot = NMerchantColossusSlot.Create(cardRemoval, ColossusModel.AlloyIcon ?? relic.Icon);
            slot.Name = "TouhouAncientsMerchantAlloy";
            if (potionContainer != null && potionContainer.GetChildCount() >= 3 &&
                potionContainer.GetChild(2) is Control targetSlot)
            {
                slot.Position = slotsContainer.GetGlobalTransform().AffineInverse() * targetSlot.GlobalPosition;
            }
            else
            {
                slot.Position = cardRemoval.Position + new Vector2(-120f, 0f);
            }
            slotsContainer.AddChild(slot);
            slot.Initialize(__instance);

            slot.Bind(alloy, () =>
            {
                var desc = new LocString("gameplay_ui", "TOUHOUANCIENTS-MERCHANT_ALLOY.description");
                desc.Add("Alloy", alloy.AlloyAmount);
                return new HoverTip(
                    new LocString("gameplay_ui", "TOUHOUANCIENTS-MERCHANT_ALLOY.title"),
                    desc,
                    ColossusModel.AlloyIcon);
            });
            created.Add(slot);
        }

        if (ProjectEntries.TryGetValue(inv, out var project))
        {
            var slot = NMerchantColossusSlot.Create(cardRemoval, relic.Icon);
            slot.Name = "TouhouAncientsMerchantColossusProject";
            slot.Position = cardRemoval.Position + new Vector2(180f, -110f);
            slotsContainer.AddChild(slot);
            slot.Initialize(__instance);
            slot.Bind(project, () =>
            {
                var desc = new LocString("rest_site_ui", "OPTION_COLOSSUS_PROJECT.description");
                desc.Add("Cost", relic.CurrentProjectCost);
                return new HoverTip(
                    new LocString("rest_site_ui", "OPTION_COLOSSUS_PROJECT.name"),
                    desc);
            });
            created.Add(slot);
        }

        if (created.Count > 0)
        {
            ExtraSlots.Remove(__instance);
            ExtraSlots.Add(__instance, created);
            AccessTools.Method(typeof(NMerchantInventory), "UpdateNavigation")?.Invoke(__instance, null);
        }
    }

    [HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.GetAllSlots))]
    [HarmonyPostfix]
    private static void IncludeColossusSlots(NMerchantInventory __instance, ref IEnumerable<NMerchantSlot> __result)
    {
        if (ExtraSlots.TryGetValue(__instance, out var list))
        {
            __result = __result.Concat(list);
        }
    }
}
