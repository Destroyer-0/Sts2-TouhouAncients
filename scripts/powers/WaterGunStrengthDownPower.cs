using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using TouhouAncients.Scripts.relics;

namespace TouhouAncients.Scripts.powers;

public class WaterGunStrengthDownPower : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => ModelDb.Relic<HighPressureWaterGun>();
    protected override bool IsPositive => false;
}
