using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Saves;
using TouhouAncients.Scripts.relics.Akyuu;

namespace TouhouAncients.Scripts;

/// <summary>
/// 先古之民：稗田阿求（Hieda no Akyuu）
/// 称号：时间线的撰写者
///
/// 仅出现在第一幕（<see cref="ShowAct"/> == 1），与涅奥、哆来咪同池均匀抽取，
/// 相关注入逻辑见 <c>scripts/Patches/Act1AncientPoolPatch.cs</c>。
/// 第 4 个选项「前去面见涅奥」与哆来咪的「离开梦境」共用一套实现
/// （<see cref="GiveupTouhouAncientAndMeetNeow"/>，按 <c>{Id.Entry}.pages.INITIAL.options.{选项名}</c> 取文案）。
/// </summary>
public class HiedaNoAkyuuAncient : TouhouAncientBase
{
    /// <summary>仅第一幕出现（具体幕数校验在基类 IsValidForAct 中完成）。</summary>
    public override int? ShowAct => 1;

    protected override LocString BlitzOptionTitle => new("ancients", "TOUHOUANCIENTS-HIEDA_NO_AKYUU_ANCIENT.blitz.title");

    /// <summary>对话文案里的 {Visits}：由对话渲染时注入 DynamicVars。</summary>
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Visits", 0m)];

    public override void CalculateVars()
    {
        base.CalculateVars();
        // 多人下各端独立计算，避免同步值互相覆盖
        if (LocalContext.IsMe(base.Owner))
        {
            int visits = SaveManager.Instance.Progress.AncientStats
                .GetValueOrDefault(base.Id)?.GetVisitsAs(base.Owner.Character.Id) ?? 0;
            base.DynamicVars["Visits"].BaseValue = visits + 1;
        }
    }

    public override Color ButtonColor => new(0.2f, 0.2f, 0.2f, 0.5f);
    public override Color DialogueColor => new(0.9f, 0.35f, 1f, 1f);

    public override string? CustomMapIconPath => "res://images/icon/MapNode/HiedaNoAkyuu_MapNode.png";
    public override string? CustomMapIconOutlinePath => "res://images/icon/MapNode/Outline/HiedaNoAkyuu_MapNode.png";
    public override string? CustomRunHistoryIconPath => "res://images/icon/Character/HiedaNoAkyuu.png";
    public override string? CustomRunHistoryIconOutlinePath => "res://images/icon/Character/Outline/HiedaNoAkyuu.png";

    protected override IReadOnlyList<TARelicOptionGroup> TARelicOptionPools =>[
        (CreateTARelicOptionPool(
            TARelicOption<MiareBrush>(),
            TARelicOption<MiareInk>(),
            TARelicOption<MiarePaper>(),
            TARelicOption<MiareInkstone>(),
            TARelicOption<YokaiBestiary>(),
            TARelicOption<CalmingTea>(),
            TARelicOption<DetectiveManuscript>(),
            TARelicOption<SignedShikishi>(),
            TARelicOption<CamelliaHairpin>(),
            TARelicOption<HardcoverBinding>(),
            TARelicOption<AncientSpecimen>(),
            TARelicOption<MedicinalCuisine>(),
            TARelicOption<ScholarCrown>()
        ), 2),
        CreateTARelicOptionPool(
            TARelicOption<YougakudanCollection>(),
            TARelicOption<ReadingGlasses>(),
            TARelicOption<SakuraComb>(),
            TARelicOption<BlankRoster>(),
            TARelicOption<BellBookmark>(),
            // 选项阶段遗物还没有 Owner，先按事件主人把两张候选牌掷定，预览才有内容
            TARelicOption<FantasyChronicle>().Prep((FantasyChronicle relic) =>
            {
                if (Owner != null) relic.SetupForPlayer(Owner);
            }),
            TARelicOption<OldNewspaper>()
            )
    ];

    /// <summary>
    /// 追加在三个遗物选项之后的第 4 个选项「前去面见涅奥」：放弃阿求的遗物，改为进入涅奥的房间。
    /// 逐玩家独立，语义与实现见 <see cref="GiveupTouhouAncientAndMeetNeow"/>。
    /// </summary>
    protected override IEnumerable<EventOption> ExtraOptions =>
    [
        GiveupTouhouAncientAndMeetNeow.CreateOption(this, GiveupTouhouAncientAndMeetNeow.MeetNeowOptionName)
    ];
}
