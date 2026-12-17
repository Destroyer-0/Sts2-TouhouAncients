using System.Collections.Generic;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using TouhouAncients.Scripts.monsters;

namespace TouhouAncients.Scripts.encounters;

/// <summary>
/// 比那名居天子挑战战斗。初始只登场天子本体，4 个要石槽位由「天乖陆离」按需召唤。
/// </summary>
public sealed class HinanawiTenshiEncounter : TouhouAncientEncounter
{
    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<HinanawiTenshiMonster>(),
        ModelDb.Monster<HinanawiKeystoneMonster>()
    ];

    /// <summary>预置槽位：天子本体 + 4 个要石槽位（初始均为空）。</summary>
    public override IReadOnlyList<string> Slots =>
    [
        "tenshi", "keystone1", "keystone2", "keystone3", "keystone4"
    ];

    public override string? CustomScenePath => "res://scenes/encounters/hinanawi_tenshi.tscn";

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters() =>
    [
        (ModelDb.Monster<HinanawiTenshiMonster>().ToMutable(), "tenshi")
    ];

    public HinanawiTenshiEncounter() : base()
    {
    }

    public override bool IsValidForAct(ActModel act) => false;
}
