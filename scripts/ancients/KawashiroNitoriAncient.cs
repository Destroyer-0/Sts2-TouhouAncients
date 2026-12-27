using System;
using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using TouhouAncients.Scripts.relics;

namespace TouhouAncients.Scripts;

public class KawashiroNitoriAncient : TouhouAncientBase
{
    public override int? ShowAct => 1;

    protected override LocString BlitzOptionTitle =>
        new("ancients", "TOUHOUANCIENTS-KAWASHIRO_NITORI_ANCIENT.blitz.title");

    public override Color ButtonColor => new(0.15f, 0.35f, 0.45f, 0.55f);
    public override Color DialogueColor => new(0.35f, 0.85f, 0.95f, 1f);

    public override string? CustomMapIconPath => "res://images/icon/MapNode/KawashiroNitori_MapNode.png";
    public override string? CustomMapIconOutlinePath => "res://images/icon/MapNode/Outline/KawashiroNitori_MapNode.png";
    public override string? CustomRunHistoryIconPath => "res://images/icon/Character/KawashiroNitori.png";
    public override string? CustomRunHistoryIconOutlinePath => "res://images/icon/Character/Outline/KawashiroNitori.png";

    public static IReadOnlyList<Type> AllNitoriRelicTypes { get; } =
    [
        typeof(CanvasPouch),
        typeof(Hihiirokane),
        typeof(CopperParts),
        typeof(GiantWrench),
        typeof(ValleyMap),
        typeof(MiniNuclearWarhead),
        typeof(CucumberBattery),
        typeof(HighPressureWaterGun),
        typeof(MisfortuneSuppressor),
        typeof(ExtendableArmRelic),
        typeof(PhysicsExcalibur),
        typeof(SupportTorpedo),
        typeof(OpticalCamouflageSuit),
        typeof(ReplicaCore),
        typeof(HolographicProjector),
        typeof(ColossusModel),
        typeof(PrecisionArmor),
        typeof(YoukaiInABox),
        typeof(ThreeDPrinter),
        typeof(UnknownBlueprint)
    ];

    protected override IReadOnlyList<TARelicOptionGroup> TARelicOptionPools =>
    [
        (CreateTARelicOptionPool(
            TARelicOption<CanvasPouch>(),
            TARelicOption<Hihiirokane>(),
            TARelicOption<CopperParts>(),
            TARelicOption<GiantWrench>(),
            TARelicOption<ValleyMap>(),
            TARelicOption<MiniNuclearWarhead>(),
            TARelicOption<CucumberBattery>(),
            TARelicOption<HighPressureWaterGun>(),
            TARelicOption<MisfortuneSuppressor>(),
            TARelicOption<ExtendableArmRelic>(),
            TARelicOption<PhysicsExcalibur>(),
            TARelicOption<SupportTorpedo>(),
            TARelicOption<OpticalCamouflageSuit>(),
            TARelicOption<ReplicaCore>(),
            TARelicOption<HolographicProjector>(),
            TARelicOption<ColossusModel>(),
            TARelicOption<PrecisionArmor>(),
            TARelicOption<YoukaiInABox>(),
            TARelicOption<ThreeDPrinter>(),
            TARelicOption<UnknownBlueprint>()
        ), 3)
    ];

    protected override IEnumerable<EventOption> ExtraOptions =>
    [
        GiveupTouhouAncientAndMeetNeow.CreateOption(this, GiveupTouhouAncientAndMeetNeow.MeetNeowOptionName)
    ];
}
