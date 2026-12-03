using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using BaseLib.Patches.Localization;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Vfx.Cards;
using TouhouAncients.Scripts.powers;
using TouhouAncients.Scripts.relics;

namespace TouhouAncients.Scripts.Patches;

/// <summary>
/// 一种卡面标记的渲染定义。标记状态由各内容自己持有（遗物的 <c>HashSet</c>、能力的内部数据等），
/// 这里只描述「命中长什么样」：额外文本、悬停提示、overlay 场景。
/// </summary>
public sealed class CardMarkStyle
{
    /// <summary>唯一标识，用于 overlay 缓存。</summary>
    public required string Id { get; init; }

    /// <summary>本地化表名（powers / relics …）。</summary>
    public required string LocTable { get; init; }

    public required string TitleKey { get; init; }

    public required string DescriptionKey { get; init; }

    public required string ExtraTextKey { get; init; }

    /// <summary>额外文本的颜色标签，如 purple / green。</summary>
    public string ExtraTextTag { get; init; } = "purple";

    /// <summary>overlay 场景路径；null 表示不挂视觉层。</summary>
    public string? OverlayScenePath { get; init; }

    /// <summary>是否命中该标记。调用前已挡掉 canonical 实例，可以直接读 Owner。</summary>
    public required Func<CardModel, bool> Predicate { get; init; }

    /// <summary>是否追加额外文本；null 表示与 <see cref="Predicate"/> 一致（可用于只跳过文本、保留光效）。</summary>
    public Func<CardModel, bool>? ExtraTextPredicate { get; init; }

    /// <summary>给悬停描述补动态变量（如命运吊坠的 {Energy}）。</summary>
    public Action<CardModel, LocString>? AddVarsToDescription { get; init; }
}

/// <summary>
/// 通用「卡牌标记」渲染层：额外文本、HoverTip、卡面 overlay。
///
/// - 额外文本走 BaseLib 的 <see cref="DescriptionOverrides.CustomizeDescription"/>（前置事件），
///   插在基础描述之后、后置关键词之前，与附魔的额外文本位置一致。
/// - overlay 走 <c>NCard.ReloadOverlay</c> Postfix，与侵蚀共用同一个 <c>OverlayContainer</c>，
///   不碰原版高亮材质。
/// - 标记状态变化后由内容侧调 <see cref="CardGlowPatch.RefreshHandCard"/>，它会回调 <see cref="Sync"/>。
/// </summary>
[HarmonyPatch]
public static class CardMarkPatch
{
    private static readonly List<CardMarkStyle> Styles = [];

    /// <summary><c>NCard._overlayContainer</c>（原版存放 overlay 的全尺寸 Control）。</summary>
    private static readonly FieldInfo OverlayContainerField =
        AccessTools.Field(typeof(NCard), "_overlayContainer");

    /// <summary>每个卡节点、每种样式各自挂的 overlay（节点销毁后自动回收）。</summary>
    private static readonly ConditionalWeakTable<NCard, Dictionary<string, Control>> Overlays = new();

    private static bool _initialized;

    /// <summary>注册所有内置标记并订阅描述修改事件；由 <c>Entry.Init</c> 显式调用（不能靠静态构造）。</summary>
    public static void Initialize()
    {
        if (_initialized) return;
        _initialized = true;

        Register(FatePendant.MarkStyle);
        Register(TricksterPower.MarkStyle);

        DescriptionOverrides.CustomizeDescription += AppendExtraTexts;
    }

    /// <summary>注册一种标记；同 Id 覆盖旧定义。</summary>
    public static void Register(CardMarkStyle style)
    {
        ArgumentNullException.ThrowIfNull(style);

        Styles.RemoveAll(existing => existing.Id == style.Id);
        Styles.Add(style);
    }

    /// <summary>该牌命中的所有标记。</summary>
    private static IEnumerable<CardMarkStyle> MarkedStyles(CardModel? card)
    {
        // 图鉴 / 卡牌预览在 canonical 模板上求值，访问 Owner 会抛异常
        if (card == null || card.IsCanonical) yield break;

        foreach (CardMarkStyle style in Styles)
        {
            if (style.Predicate(card)) yield return style;
        }
    }

    private static void AppendExtraTexts(CardModel card, Creature? target, ref string description)
    {
        foreach (CardMarkStyle style in MarkedStyles(card))
        {
            if (style.ExtraTextPredicate != null && !style.ExtraTextPredicate(card)) continue;

            string extra = new LocString(style.LocTable, style.ExtraTextKey).GetFormattedText();
            if (string.IsNullOrEmpty(extra)) continue;

            description += $"\n[{style.ExtraTextTag}]{extra}[/{style.ExtraTextTag}]";
        }
    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.HoverTips), MethodType.Getter)]
    [HarmonyPostfix]
    private static void HoverTipsPostfix(CardModel __instance, ref IEnumerable<IHoverTip> __result)
    {
        List<IHoverTip>? tips = null;

        foreach (CardMarkStyle style in MarkedStyles(__instance))
        {
            var description = new LocString(style.LocTable, style.DescriptionKey);
            style.AddVarsToDescription?.Invoke(__instance, description);
            (tips ??= []).Add(new HoverTip(new LocString(style.LocTable, style.TitleKey), description));
        }

        if (tips != null) __result = __result.Concat(tips);
    }

    [HarmonyPatch(typeof(NCard), "ReloadOverlay")]
    [HarmonyPostfix]
    private static void ReloadOverlayPostfix(NCard __instance)
    {
        Sync(__instance);
    }

    /// <summary>
    /// 消耗特效把卡节点塞进 SubViewport，再由燃烧 shader 整幅调色（亮部 LUT 起点近黑紫），
    /// 叠在卡上的 overlay 会被一起染色成黑影，所以进特效前必须摘掉。
    /// </summary>
    [HarmonyPatch(typeof(NCardExhaustVfx), nameof(NCardExhaustVfx.Create))]
    [HarmonyPostfix]
    private static void ExhaustVfxCreatePostfix(NCard __0)
    {
        UnmountAll(__0);
    }

    [HarmonyPatch(typeof(NCardExhaustQuickVfx), nameof(NCardExhaustQuickVfx.Create))]
    [HarmonyPostfix]
    private static void ExhaustQuickVfxCreatePostfix(NCard __0)
    {
        UnmountAll(__0);
    }

    /// <summary>
    /// 按卡牌模型同步标记层。
    /// 牌离开手牌/打出区后 <c>NCard.FindOnTable</c> 一律返回 null，
    /// 但 overlay 还挂在卡节点上（会被消耗特效的燃烧 shader 染成黑影），所以找不到节点时按已挂 overlay 反查清理。
    /// </summary>
    public static void Sync(CardModel? card)
    {
        if (card == null || card.IsCanonical) return;

        NCard? node = NCard.FindOnTable(card, card.Pile?.Type);
        if (node != null)
        {
            Sync(node);
            return;
        }

        foreach (KeyValuePair<NCard, Dictionary<string, Control>> entry in Overlays)
        {
            if (!GodotObject.IsInstanceValid(entry.Key)) continue;
            if (entry.Key.Model != card) continue;

            UnmountAll(entry.Key);
        }
    }

    /// <summary>按当前标记状态同步某张卡节点上的各样式 overlay（新增 / 移除）。</summary>
    public static void Sync(NCard? cardNode)
    {
        if (cardNode == null) return;
        if (!GodotObject.IsInstanceValid(cardNode)) return;
        if (!cardNode.IsNodeReady()) return;

        CardModel? card = cardNode.Model;
        if (card == null) return;

        foreach (CardMarkStyle style in Styles)
        {
            if (style.OverlayScenePath == null) continue;

            bool shouldShow = !card.IsCanonical && style.Predicate(card);
            bool hasOverlay = TryGetOverlay(cardNode, style, out Control? existing) &&
                              existing != null &&
                              GodotObject.IsInstanceValid(existing);

            if (shouldShow && !hasOverlay) Mount(style, cardNode);
            else if (!shouldShow && hasOverlay) Unmount(style, cardNode);
        }
    }

    /// <summary>摘掉某张卡节点上本系统的全部 overlay（进消耗特效的 SubViewport 前必须清）。</summary>
    public static void UnmountAll(NCard? cardNode)
    {
        if (cardNode == null) return;
        if (!GodotObject.IsInstanceValid(cardNode)) return;
        if (!Overlays.TryGetValue(cardNode, out Dictionary<string, Control>? map) || map.Count == 0) return;

        foreach (Control overlay in map.Values.ToArray())
        {
            if (overlay == null || !GodotObject.IsInstanceValid(overlay)) continue;
            overlay.GetParent()?.RemoveChild(overlay);
            overlay.QueueFree();
        }

        map.Clear();
    }

    private static bool TryGetOverlay(NCard cardNode, CardMarkStyle style, out Control? overlay)
    {
        overlay = null;
        return Overlays.TryGetValue(cardNode, out Dictionary<string, Control>? map) &&
               map.TryGetValue(style.Id, out overlay);
    }

    private static void Mount(CardMarkStyle style, NCard cardNode)
    {
        if (style.OverlayScenePath is not { } scenePath) return;
        if (OverlayContainerField.GetValue(cardNode) is not Node container) return;
        if (!GodotObject.IsInstanceValid(container)) return;

        // 与原版 AfflictionModel.CreateOverlay 一致，走预加载缓存才能随 PCK 导出
        Control? overlay = PreloadManager.Cache.GetScene(scenePath)
            ?.Instantiate<Control>(PackedScene.GenEditState.Disabled);
        if (overlay == null)
        {
            Log.Warn($"[TouhouAncients] 卡牌标记 overlay 加载失败：{scenePath}");
            return;
        }

        overlay.MouseFilter = Control.MouseFilterEnum.Ignore;

        container.AddChild(overlay);
        Overlays.GetValue(cardNode, _ => new Dictionary<string, Control>())[style.Id] = overlay;
    }

    private static void Unmount(CardMarkStyle style, NCard cardNode)
    {
        if (!Overlays.TryGetValue(cardNode, out Dictionary<string, Control>? map)) return;
        if (!map.Remove(style.Id, out Control? overlay)) return;

        if (overlay == null || !GodotObject.IsInstanceValid(overlay)) return;
        overlay.GetParent()?.RemoveChild(overlay);
        overlay.QueueFree();
    }
}
