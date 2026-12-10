using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.powers;

public class FakeDreamFantasyPower: TouhouAncientPowerModel
{
    public override PowerType Type => PowerType.None;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;

    private class Data
    {
        public Dictionary<Creature,decimal> CreatureHpDictionary = new Dictionary<Creature, decimal>();
    }
    protected override object? InitInternalData()
    {
        return new Data();
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target == null) return 0;
        if (!GetInternalData<Data>().CreatureHpDictionary.TryGetValue(target, out var value)) return 0;
        // 与 DreamNatureIntent 的显示公式保持一致：向上取整 + 最少 2 点
        return Math.Max(2m, Math.Ceiling(value / 12m));
    }

    public void SetCreatureHp(Creature creature, decimal value)
    {
        GetInternalData<Data>().CreatureHpDictionary[creature] = value;
    }
}