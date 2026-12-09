using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace TouhouAncients.Scripts.powers;

public class KeystonePower : TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => false;

    /// <summary>构造带实时伤害值的悬停提示（隐藏 Power 默认不生成 HoverTips）。</summary>
    public HoverTip CreateHoverTip()
    {
        LocString desc = SmartDescription;
        desc.Add("Amount", Amount);
        return new HoverTip(this, desc.GetFormattedText(), isSmart: true);
    }
}