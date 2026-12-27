using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace TouhouAncients.Scripts.relics;

/// <summary>巨大扳手</summary>
[Pool(typeof(EventRelicPool))]
public class GiantWrench : TouhouAncientRelics
{
    private const int SelfDamage = 14;
    private const int UpgradeCount = 3;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(SelfDamage, ValueProp.Unblockable | ValueProp.Unpowered),
        new CardsVar(UpgradeCount)
    ];

    public override async Task AfterObtained()
    {
        Flash();
        await CreatureCmd.Damage(
            new ThrowingPlayerChoiceContext(),
            Owner.Creature,
            SelfDamage,
            ValueProp.Unblockable | ValueProp.Unpowered,
            null,
            null,
            null);

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.UpgradeSelectionPrompt, UpgradeCount);
        var selected = (await CardSelectCmd.FromDeckForUpgrade(Owner, prefs)).ToList();
        foreach (var card in selected)
        {
            CardCmd.Upgrade(card);
        }
        if (selected.Count > 0)
        {
            CardCmd.Preview(selected);
        }
    }
}
