using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Badges;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace TouhouAncients.Scripts.badges;

/// <summary>使用梦想封印退治至少 20 个敌人。</summary>
public class CrimsonKiller : TouhouAncientBadge
{
    internal const string FlagId = "touhouancients-crimsonkiller";
    internal const string CountId = "touhouancients-crimsonkiller-count";

    public const int RequiredKills = 20;

    public CrimsonKiller() : base(requiresWin: false, multiplayerOnly: false)
    {
    }

    public override string DefaultFileName => "HakureiGohei";

    public override BadgeRarity Rarity(SerializableRun run, SerializablePlayer player) => BadgeRarity.Gold;

    public override bool IsObtained(SerializableRun run, SerializablePlayer player) => BadgeFlags.Get(player, FlagId);

    public static void Unlock(Player player) => BadgeFlags.Set(player, FlagId);

    public static void RegisterSave()
    {
        BadgeFlags.Register(FlagId);
        BadgeFlags.RegisterInt(CountId);
    }

    internal static void AddKill(Player player)
    {
        if (BadgeFlags.Increment(player, CountId) >= RequiredKills)
        {
            Unlock(player);
        }
    }
}
