using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace TouhouAncients.Scripts.relics;

/// <summary>溪谷地图</summary>
[Pool(typeof(EventRelicPool))]
public class ValleyMap : TouhouAncientRelics
{
    protected override bool BlockedInBlitz => true;

    public override bool HasUponPickupEffect => true;

    private int _actIndex = -1;

    [SavedProperty]
    public int TouhouAncients_ActIndex
    {
        get => _actIndex;
        set
        {
            AssertMutable();
            _actIndex = value;
        }
    }

    public override async Task AfterObtained()
    {
        TouhouAncients_ActIndex = Owner.RunState.CurrentActIndex;
        await RunManager.Instance.GenerateMap();
    }

    public override ActMap ModifyGeneratedMap(IRunState runState, ActMap map, int actIndex)
    {
        if (TouhouAncients_ActIndex != actIndex) return map;
        return new ValleyMapAct(runState);
    }
}
