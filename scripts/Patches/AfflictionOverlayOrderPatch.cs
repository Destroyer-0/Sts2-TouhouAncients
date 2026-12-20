using System.Runtime.CompilerServices;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.UI;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Cards;
using TouhouAncients.Scripts.Afflictions;
using TouhouAncients.Scripts.Vfx;

namespace TouhouAncients.Scripts.Patches;

/// <summary>
/// 把需要盖住整张牌的侵蚀 overlay 提到最上层。
/// 原版 card.tscn 里 OverlayContainer 排在 Portrait/Frame/DescriptionLabel 之后、
/// TitleBanner/TitleLabel/TypePlaque/EnergyIcon 之前，原生就只盖卡图+卡框+描述，不遮横幅与费用球。
/// 魔力躁动要整张牌抖动，必须挪到 CardContainer 末尾；阴谋要的正是原位那个范围，不要动。
/// 侵蚀消失后再挪回原索引（原版移除 overlay 依赖 OverlayContainer 仍是它的父节点）。
/// 「叛乱之潮」不再用 overlay —— 卡图倒转见下方 <see cref="AfflictionPortraitFlipPatch"/>。
/// </summary>
[HarmonyPatch]
public static class AfflictionOverlayOrderPatch
{
    /// <summary>首次接触时记录的原版索引；之后不再更新（挪动过就不再是原版位置）。
    /// 用 StrongBox 包一层：ConditionalWeakTable 的 TValue 必须是引用类型。</summary>
    private static readonly ConditionalWeakTable<NCard, StrongBox<int>> OriginalIndices = new();

    [HarmonyPatch(typeof(NCard), "ReloadOverlay")]
    [HarmonyPostfix]
    private static void ReloadOverlayPostfix(NCard __instance)
    {
        if (!GodotObject.IsInstanceValid(__instance)) return;

        Control? body = __instance.Body;
        Node? container = __instance.OverlayContainer;
        if (body == null || container == null) return;
        if (!GodotObject.IsInstanceValid(body) || !GodotObject.IsInstanceValid(container)) return;
        if (container.GetParent() != body) return; // 结构不符就别动

        int count = body.GetChildCount();
        if (count == 0) return;

        int originalIndex = OriginalIndices.GetValue(
            __instance,
            card => new StrongBox<int>(card.Body.GetChildren().IndexOf(card.OverlayContainer))).Value;

        // 只有魔力躁动需要盖住整张牌；其余保持原版位置（阴谋要的就是只遮卡图/卡框/描述）
        bool onTop = __instance.Model?.Affliction is ManaRestlessness;
        int target = onTop ? count - 1 : Mathf.Clamp(originalIndex, 0, count - 1);

        if (container.GetIndex() != target)
        {
            body.MoveChildSafely(container, onTop ? -1 : target);
        }
    }
}

/// <summary>
/// 「叛乱之潮」的卡图倒转：直接把 <c>%Portrait</c> 节点绕自身中心转 180°。
/// 卡框在卡图之后绘制，会自然裁掉旋转后的边缘，不需要屏幕回读，也没有边缘伪影。
/// </summary>
[HarmonyPatch]
public static class AfflictionPortraitFlipPatch
{
    /// <summary>只记录本补丁改过的卡，避免误清游戏自身设置过的旋转。</summary>
    private static readonly ConditionalWeakTable<NCard, object> Flipped = new();

    [HarmonyPatch(typeof(NCard), "ReloadOverlay")]
    [HarmonyPostfix]
    private static void ReloadOverlayPostfix(NCard __instance)
    {
        if (!GodotObject.IsInstanceValid(__instance)) return;
        if (__instance.GetNodeOrNull<TextureRect>("%Portrait") is not { } portrait) return;

        if (__instance.Model?.Affliction is RebellionTide)
        {
            Flipped.GetValue(__instance, _ => new object());
            portrait.Rotation = Mathf.Pi; // pivot 就是卡图中心，原地翻转
        }
        else if (Flipped.Remove(__instance))
        {
            portrait.Rotation = 0f;
        }
    }
}

/// <summary>
/// 「阴谋」的卡图高对比数字化：直接给 <c>%Portrait</c> / <c>%AncientPortrait</c> 挂共享
/// <c>conspiracy_portrait.gdshader</c> 并同步图集 <c>uv_region</c>，由原版卡框自然裁剪且不碰文字。
/// <c>Reload</c> 走 <c>Priority.Last</c> 以确保排在 <see cref="cards.AncientCardFramePatch"/> 清材质之后。
/// </summary>
[HarmonyPatch]
public static class AfflictionConspiracyPortraitPatch
{
    [HarmonyPatch(typeof(NCard), "ReloadOverlay")]
    [HarmonyPostfix]
    private static void ReloadOverlayPostfix(NCard __instance) => Sync(__instance);

    [HarmonyPatch(typeof(NCard), "Reload")]
    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    private static void ReloadPostfix(NCard __instance) => Sync(__instance);

    [HarmonyPatch(typeof(NCard), "UpdatePortrait")]
    [HarmonyPostfix]
    private static void UpdatePortraitPostfix(NCard __instance) => Sync(__instance);

    [HarmonyPatch(typeof(NCard), nameof(NCard.SetPortraitTexture))]
    [HarmonyPostfix]
    private static void SetPortraitTexturePostfix(NCard __instance) => Sync(__instance);

    private static void Sync(NCard card)
    {
        if (!GodotObject.IsInstanceValid(card) || !card.IsNodeReady()) return;

        bool active = card.Model?.Affliction is Conspiracy && card.Visibility == ModelVisibility.Visible;
        ShaderMaterial? mat = active ? NConspiracyOverlay.GetSharedPortraitMaterial() : null;

        ApplyToPortrait(card.GetNodeOrNull<TextureRect>("%Portrait"), active, mat);
        ApplyToPortrait(card.GetNodeOrNull<TextureRect>("%AncientPortrait"), active, mat);
    }

    private static void ApplyToPortrait(TextureRect? portrait, bool active, ShaderMaterial? mat)
    {
        if (portrait == null || !GodotObject.IsInstanceValid(portrait)) return;

        if (active && mat != null)
        {
            // 不覆盖未解锁模糊等其它专用材质
            if (portrait.Material != null && portrait.Material != mat) return;

            if (portrait.Material != mat)
            {
                portrait.Material = mat;
            }

            portrait.SetInstanceShaderParameter(
                NConspiracyOverlay.ParamUvRegion,
                ImageHelper.GetAtlasUvRegion(portrait.Texture));
            portrait.QueueRedraw();
        }
        else if (portrait.Material is ShaderMaterial cur
            && cur.Shader?.ResourcePath == NConspiracyOverlay.PortraitShaderPath)
        {
            portrait.Material = null;
            portrait.QueueRedraw();
        }
    }
}
