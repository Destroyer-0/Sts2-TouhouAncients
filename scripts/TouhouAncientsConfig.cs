using System;
using BaseLib.Config;
using BaseLib.Config.UI;
using Godot;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.addons.mega_text;

namespace TouhouAncients.Scripts;

/// <summary>
/// 强制出现先古之民选项（单选）
/// </summary>
public enum ForcedAncientOption
{
    None,
    Reimu灵梦,
    Sanae早苗,
    Remilia蕾米,
    Satori小五,
    Nina贝子,
    Tenshi天子,
    Tewi帝,
    Seija正邪,
    Medicine梅蒂欣,
    Yuyuko幽幽子,
    Kaguya辉夜,
    Marisa魔理沙,
    Yuuma饕餮,
    Junko纯狐,
    Yorigami依神姐妹,
    Mamizou猯藏,
    // 蔷薇偶像暂时下线，恢复时取消注释
    // Koishi蔷薇偶像
}

/// <summary>
/// TouhouAncients Mod 配置
/// </summary>
public class TouhouAncientsConfig : SimpleModConfig
{
    /// <summary>
    /// 先古之民背景里的其它东方 Mod 推荐按钮总开关。
    /// 必须留在类的最前面且不带 [ConfigSection]：BaseLib 按源码顺序排设置行，无分区头的行直接挂在最顶部。
    /// </summary>
    [ConfigHoverTip]
    public static bool EnableWorkshopRecommend { get; set; } = true;

    /// <summary>
    /// 先古之民入场动画总开关。关闭后进入先古之民房间不再播放 shader 演出。
    /// </summary>
    [ConfigHoverTip]
    public static bool EnableEntranceAnimation { get; set; } = true;

    /// <summary>
    /// 入场动画播放速度倍率。演出全由单个 progress 驱动，等比加速不会出现特效失步。
    /// 动画关闭时本行隐藏。
    /// </summary>
    [ConfigHoverTip]
    [ConfigVisibleIf(nameof(EnableEntranceAnimation))]
    [ConfigSlider(1, 2, 0.1, Format = "×{0:0.0}")]
    public static float EntranceAnimationSpeed { get; set; } = 1f;

    /// <summary>
    /// 强制出现的先古之民（单选，选中的一定会刷新）。行标签仍取 TOUHOUANCIENTS-FORCED_ANCIENT_2.title。
    /// 不加 [ConfigSection]：本 Mod 只有一个分区标题（初始先古之民配置），单独给这两下拉开分区只会多出重复标题。
    /// </summary>
    public static ForcedAncientOption ForcedAncient_2 { get; set; } = ForcedAncientOption.None;

    public static ForcedAncientOption ForcedAncient_3 { get; set; } = ForcedAncientOption.None;

    /// <summary>
    /// 本次运行实际生效的强制 Ancient（局内字段，非设置项，不写入配置文件）。
    /// 开局时由 AncientRunSavedData 提交：主机/单人拷贝本机设置，客户端从开局包尾读主机数据。
    /// ShouldForceSpawn 只读取这两个字段。非主机端的本地设置文件不被修改。
    /// [ConfigIgnore]：不显示在设置 UI，也不参与配置文件的读写。
    /// </summary>
    [ConfigIgnore]
    public static ForcedAncientOption ForcedAncient_2_Run { get; set; } = ForcedAncientOption.None;

    [ConfigIgnore]
    public static ForcedAncientOption ForcedAncient_3_Run { get; set; } = ForcedAncientOption.None;

    /// <summary>
    /// 本次运行实际生效的禁用掩码（运行期字段，非设置项，不写入配置文件）。
    /// 位 i 对应 <see cref="GetBanBit"/> 定义的 Ancient；null 表示未同步（回退本地配置）。
    /// 开局时由 AncientRunSavedData 写入（主机提交本机掩码，客户端从开局包尾读取），
    /// 保证各端候选池一致（BanAncientPatch 的 Transpiler 过滤依赖此字段）。
    /// [ConfigIgnore]：不显示在设置 UI，也不参与配置文件的读写。
    /// </summary>
    [ConfigIgnore]
    public static ulong? BannedMask_Run { get; set; }

    /// <summary>
    /// 由本地禁用配置构造运行期掩码（开局提交时由 AncientRunSavedData 调用）。
    /// 位序必须与 <see cref="GetBanBit"/> 保持一致。
    /// </summary>
    public static ulong BuildBannedMask()
    {
        ulong mask = 0;
        if (BanNonupeipe) mask |= 1UL << 0;
        if (BanVakuu) mask |= 1UL << 1;
        if (BanTanx) mask |= 1UL << 2;
        if (BanOrobus) mask |= 1UL << 3;
        if (BanPaerl) mask |= 1UL << 4;
        if (BanTezcataras) mask |= 1UL << 5;
        if (BanDarv) mask |= 1UL << 6;
        if (BanReimu) mask |= 1UL << 7;
        if (BanSanae) mask |= 1UL << 8;
        if (BanMarisa) mask |= 1UL << 9;
        if (BanSatori) mask |= 1UL << 10;
        if (BanTewi) mask |= 1UL << 11;
        if (BanSeija) mask |= 1UL << 12;
        if (BanMedicine) mask |= 1UL << 13;
        if (BanNina) mask |= 1UL << 14;
        if (BanRemilia) mask |= 1UL << 15;
        if (BanTenshi) mask |= 1UL << 16;
        if (BanYuyuko) mask |= 1UL << 17;
        if (BanKaguya) mask |= 1UL << 18;
        if (BanJunko) mask |= 1UL << 19;
        if (BanYuuma) mask |= 1UL << 20;
        if (BanYorigami) mask |= 1UL << 21;
        if (BanMamizou) mask |= 1UL << 22;
        if (BanNeow) mask |= 1UL << 23;
        if (BanDoremySweet) mask |= 1UL << 24;
        // 写进掩码是为了随联机包尾同步，各端候选池才一致。
        if (BanHiedaNoAkyuu) mask |= 1UL << 25;
        // 蔷薇偶像暂时下线：固定置位。恢复时改回 if (BanIdleKoishi)
        mask |= 1UL << 26;
        if (BanKawashiroNitori) mask |= 1UL << 27;
        return mask;
    }

    /// <summary>
    /// 返回 Type 对应的禁用位（0~25）；未识别的 Ancient 返回 -1。
    /// 位序必须与 <see cref="BuildBannedMask"/> 保持一致。
    /// </summary>
    private static int GetBanBit(Type type)
    {
        return type.Name switch
        {
            nameof(Nonupeipe) => 0,
            nameof(Vakuu) => 1,
            nameof(Tanx) => 2,
            nameof(Orobas) => 3,
            nameof(Pael) => 4,
            nameof(Tezcatara) => 5,
            nameof(Darv) => 6,
            nameof(HakureiReimuAncient) => 7,
            nameof(KotiyaSanaeAncient) => 8,
            nameof(KirisameMarisaAncient) => 9,
            nameof(KomejiSatoriAncient) => 10,
            nameof(InabaTewiAncient) => 11,
            nameof(KijinSeijaAncient) => 12,
            nameof(MedicineMelancholyAncient) => 13,
            nameof(WatariNinaAncient) => 14,
            nameof(RemiliaScarletAncient) => 15,
            nameof(HinanawiTenshiAncient) => 16,
            nameof(SaigyoujiYuyukoAncient) => 17,
            nameof(HouraisanKaguyaAncient) => 18,
            nameof(JunkoAncient) => 19,
            nameof(ToutetsuYuumaAncient) => 20,
            nameof(YorigamiSisterAncient) => 21,
            nameof(FutatsuiwaMamizouAncient) => 22, // 猯藏 Ancient 类暂被注释，恢复时取消注释（BuildBannedMask 已预留第 22 位）
            nameof(Neow) => 23, // 原版涅奥，仅第一幕出现，禁用判定见 IsBaseGameAncientBanned 与 Act1AncientPoolPatch
            nameof(DoremySweetAncient) => 24, // 哆来咪·苏伊特，仅第一幕出现，与涅奥同池抽取
            nameof(HiedaNoAkyuuAncient) => 25, // 稗田阿求，仅第一幕出现，与涅奥、哆来咪同池抽取
            nameof(IdleKoishiAncient) => 26, // 蔷薇偶像，仅第二幕出现
            nameof(KawashiroNitoriAncient) => 27, // 河城荷取，仅第一幕出现
            _ => -1
        };
    }

    /// <summary>
    /// 检查某个 Ancient 是否被禁止（实例版本，委托 Type 版本统一走运行期掩码）
    /// </summary>
    public static bool IsAncientBanned(TouhouAncientBase type)
    {
        return IsAncientBanned(type.GetType());
    }

    /// <summary>
    /// 检查某个 Ancient 是否被禁止（Type 版本，供 Patch 使用）
    /// 运行期掩码优先（各端一致的主机配置）；未同步时回退本地配置。
    /// </summary>
    public static bool IsAncientBanned(Type type)
    {
        if (BannedMask_Run is ulong mask)
        {
            int bit = GetBanBit(type);
            return bit >= 0 && ((mask >> bit) & 1UL) != 0;
        }
        return type.Name switch
        {
            nameof(HakureiReimuAncient) => BanReimu,
            nameof(KotiyaSanaeAncient) => BanSanae,
            nameof(RemiliaScarletAncient) => BanRemilia,
            nameof(KomejiSatoriAncient) => BanSatori,
            nameof(WatariNinaAncient) => BanNina,
            nameof(MedicineMelancholyAncient) => BanMedicine,
            nameof(HinanawiTenshiAncient) => BanTenshi,
            nameof(InabaTewiAncient) => BanTewi,
            nameof(KijinSeijaAncient) => BanSeija,
            nameof(SaigyoujiYuyukoAncient) => BanYuyuko,
            nameof(HouraisanKaguyaAncient) => BanKaguya,
            nameof(KirisameMarisaAncient) => BanMarisa,
            nameof(JunkoAncient) => BanJunko,
            nameof(ToutetsuYuumaAncient) => BanYuuma,
            nameof(YorigamiSisterAncient) => BanYorigami,
            nameof(FutatsuiwaMamizouAncient) => BanMamizou,
            nameof(DoremySweetAncient) => BanDoremySweet,
            nameof(HiedaNoAkyuuAncient) => BanHiedaNoAkyuu,
            nameof(KawashiroNitoriAncient) => BanKawashiroNitori,
            nameof(IdleKoishiAncient) => true, // 蔷薇偶像暂时下线，恢复时改回 BanIdleKoishi
            _ => false
        };
    }

    /// <summary>
    /// 检查某个基础游戏 Ancient 是否被禁止（实例版本，委托 Type 版本统一走运行期掩码）
    /// </summary>
    public static bool IsBaseGameAncientBanned(AncientEventModel ancient)
    {
        return IsBaseGameAncientBanned(ancient.GetType());
    }

    /// <summary>
    /// 检查某个基础游戏 Ancient 是否被禁止（Type 版本，供 Patch 使用）
    /// 运行期掩码优先（各端一致的主机配置）；未同步时回退本地配置。
    /// </summary>
    public static bool IsBaseGameAncientBanned(Type type)
    {
        if (BannedMask_Run is ulong mask)
        {
            int bit = GetBanBit(type);
            return bit >= 0 && ((mask >> bit) & 1UL) != 0;
        }
        return type.Name switch
        {
            nameof(Nonupeipe) => BanNonupeipe,
            nameof(Vakuu) => BanVakuu,
            nameof(Orobas) => BanOrobus,
            nameof(Pael) => BanPaerl,
            nameof(Tezcatara) => BanTezcataras,
            nameof(Darv) => BanDarv,
            nameof(Tanx) => BanTanx,
            nameof(Neow) => BanNeow,
            _ => false
        };
    }
    
    /// <summary>
    /// 检查某个 Ancient 是否被强制出现（运行时类型版本）
    /// </summary>
    public static bool IsAncientForced(TouhouAncientBase type, int actNumber)
    {
        var option= actNumber switch
        {
            2 => ForcedAncient_2_Run,
            3 => ForcedAncient_3_Run,
            _ => ForcedAncientOption.None
        };

        return option switch
        {
            ForcedAncientOption.Reimu灵梦 when type is HakureiReimuAncient => true,
            ForcedAncientOption.Sanae早苗 when type is KotiyaSanaeAncient => true,
            ForcedAncientOption.Remilia蕾米 when type is RemiliaScarletAncient => true,
            ForcedAncientOption.Satori小五 when type is KomejiSatoriAncient => true,
            ForcedAncientOption.Nina贝子 when type is WatariNinaAncient => true,
            ForcedAncientOption.Tenshi天子 when type is HinanawiTenshiAncient => true,
            ForcedAncientOption.Tewi帝 when type is InabaTewiAncient => true,
            ForcedAncientOption.Medicine梅蒂欣 when type is MedicineMelancholyAncient => true,
            ForcedAncientOption.Seija正邪 when type is KijinSeijaAncient => true,
            ForcedAncientOption.Yuyuko幽幽子 when type is SaigyoujiYuyukoAncient => true,
            ForcedAncientOption.Marisa魔理沙 when type is KirisameMarisaAncient => true,
            ForcedAncientOption.Kaguya辉夜 when type is HouraisanKaguyaAncient => true,
            ForcedAncientOption.Yuuma饕餮 when type is ToutetsuYuumaAncient => true,
            ForcedAncientOption.Junko纯狐 when type is JunkoAncient => true,
            ForcedAncientOption.Yorigami依神姐妹 when type is YorigamiSisterAncient => true,
            ForcedAncientOption.Mamizou猯藏 when type is FutatsuiwaMamizouAncient => true,
            // ForcedAncientOption.Koishi蔷薇偶像 when type is IdleKoishiAncient => true, // 蔷薇偶像暂时下线
            _ => false
        };
    }
    

    [ConfigSection("ChallengeConfig")]

    /// <summary>
    /// 击败先古之民（挑战战斗胜利）后恢复已损失生命值的比例（%）。0 表示不给回血奖励。
    /// </summary>
    [ConfigSlider(0, 100, 1, Format = "{0}%")]
    public static int ChallengeHealPercent { get; set; } = 35;

    /// <summary>
    /// 客户端使用的回血比例：开局/读档时从开局包尾读取的房主值。
    /// 客户端不能读本机设置，否则各端算出不同 HP，校验和会分叉。
    /// </summary>
    [ConfigIgnore]
    public static int ChallengeHealPercent_Run { get; set; } = 35;

    /// <summary>
    /// 挑战结算实际使用的回血比例（%），实时取值：单人/房主读本机设置，客户端读房主同步值。
    /// </summary>
    public static int EffectiveChallengeHealPercent =>
        RunManager.Instance.NetService is { Type: NetGameType.Client }
            ? ChallengeHealPercent_Run
            : ChallengeHealPercent;
    
    
    /// <summary>
    /// 初始先古之民配置：只作用于**第一幕**出现的先古之民
    /// （原版涅奥 <c>Neow</c> 与本 Mod 哆来咪·苏伊特 <c>DoremySweetAncient</c>、稗田阿求 <c>HiedaNoAkyuuAncient</c>）。
    /// 三者同池均匀抽取，禁用后该先古之民不再参与第一幕抽取；
    /// 若全部被禁用且本 Mod 没有其它一层先古之民，则兜底保留原版抽签结果（涅奥），
    /// 避免第一幕没有可抽取的先古之民。
    /// </summary>
    [ConfigSection("InitialAncientConfig")]

    /// <summary>
    /// 禁用涅奥（原版，仅第一幕出现）
    /// </summary>
    public static bool BanNeow { get; set; } = false;

    /// <summary>
    /// 禁用哆来咪·苏伊特（仅第一幕出现）
    /// </summary>
    public static bool BanDoremySweet { get; set; } = false;

    /// <summary>
    /// 禁用稗田阿求（仅第一幕出现）
    /// </summary>
    public static bool BanHiedaNoAkyuu { get; set; } = false;

    /// <summary>
    /// 禁用河城荷取（仅第一幕出现）
    /// </summary>
    public static bool BanKawashiroNitori { get; set; } = false;

    /// <summary>
    /// 配置该列表中先古之民不出现
    /// </summary>
    [ConfigSection("BannedAncients")]
    
    /// <summary>
    /// 一键禁用所有原版先古之民（点击后自动将6个原版Ancient的禁用开关打开）
    /// </summary>
    [ConfigButton("BanAllBasegameAction")]
    public void BanAllBasegame()
    {
        BanNonupeipe = true;
        BanVakuu = true;
        BanOrobus = true;
        BanPaerl = true;
        BanTezcataras = true;
        BanDarv = true;
        BanTanx = true;
    }
    public static bool BanOrobus { get; set; } = false;
    public static bool BanTezcataras { get; set; } = false;
    public static bool BanPaerl { get; set; } = false;
    public static bool BanDarv { get; set; } = false;
    public static bool BanVakuu { get; set; } = false;
    public static bool BanNonupeipe { get; set; } = false;
    public static bool BanTanx { get; set; } = false;
    public static bool BanReimu { get; set; } = false;
    public static bool BanSanae { get; set; } = false;
    public static bool BanMarisa { get; set; } = false;
    public static bool BanSatori { get; set; } = false;
    public static bool BanTewi { get; set; } = false;
    public static bool BanSeija { get; set; } = false;
    public static bool BanMedicine { get; set; } = false;
    public static bool BanNina { get; set; } = false;
    public static bool BanRemilia { get; set; } = false;
    public static bool BanTenshi { get; set; } = false;
    public static bool BanYuyuko { get; set; } = false;
    public static bool BanKaguya { get; set; } = false;
    public static bool BanJunko { get; set; } = false;
    public static bool BanYuuma { get; set; } = false;
    public static bool BanYorigami { get; set; } = false;
    public static bool BanMamizou { get; set; } = false;

    /// <summary>禁用蔷薇偶像（仅第二幕出现）—— 暂时下线，恢复时取消注释</summary>
    // public static bool BanIdleKoishi { get; set; } = false;

    // ───────────────────────── 设置界面：第一幕先古之民全禁用提示 ─────────────────────────

    /// <summary>警告行所在的分区名，与 [ConfigSection] 的字符串一致。</summary>
    private const string InitialAncientSectionName = "InitialAncientConfig";

    /// <summary>警告文案的本地化键（settings_ui）。</summary>
    private const string Act1AncientBanWarningKey = "TOUHOUANCIENTS-ACT1_ANCIENT_BAN_WARNING.body";

    /// <summary>在「初始先古之民配置」的开关下方补一行警告（三者同池，全禁用会抽空一层）。</summary>
    public override void SetupConfigUI(Control optionContainer)
    {
        base.SetupConfigUI(optionContainer);

        // 这行提示可有可无；BaseLib 会因 SetupConfigUI 抛异常把整页换成错误提示，所以出错只记日志。
        try
        {
            AddAct1AncientBanWarning(optionContainer);
        }
        catch (Exception ex)
        {
            Log.Warn($"[TouhouAncients] 设置页警告行创建失败：{ex}");
        }
    }

    /// <summary>创建警告行，并订阅配置变化刷新显隐。</summary>
    private void AddAct1AncientBanWarning(Control optionContainer)
    {
        Control? host = FindInitialAncientSectionContent(optionContainer);
        if (host == null)
        {
            return;
        }

        string warningText = new LocString("settings_ui", Act1AncientBanWarningKey).GetFormattedText();
        MegaRichTextLabel label = ModConfig.CreateRawLabelControl(warningText, 26);
        label.FitContent = true;
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.SizeFlagsHorizontal = Control.SizeFlags.Fill | Control.SizeFlags.Expand;
        // 暖红色，与设置页普通文字区分
        label.AddThemeColorOverride("default_color", new Color(0.977f, 0.62f, 0.45f));

        MarginContainer row = new MarginContainer
        {
            Name = "Act1AncientBanWarning",
            Visible = false,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        row.AddThemeConstantOverride("margin_left", 12);
        row.AddThemeConstantOverride("margin_right", 12);
        row.AddThemeConstantOverride("margin_top", 8);
        row.AddChild(label);
        host.AddChild(row);

        RefreshAct1AncientBanWarning(row);

        // 回调登记进 BaseLib 的列表，设置页关闭时由 ClearUIEventHandlers 统一注销。
        EventHandler onConfigChanged = (_, _) => RefreshAct1AncientBanWarning(row);
        ConfigChanged += onConfigChanged;
        _configChangedHandlers.Add(onConfigChanged);

        Action onConfigReloaded = () => RefreshAct1AncientBanWarning(row);
        OnConfigReloaded += onConfigReloaded;
        _configReloadedHandlers.Add(onConfigReloaded);
    }

    /// <summary>取「初始先古之民配置」分区的内部容器；BaseLib 把分区节点命名为 CollapsibleSection_&lt;分区名&gt;。</summary>
    private static VBoxContainer? FindInitialAncientSectionContent(Control optionContainer)
    {
        foreach (Node child in optionContainer.GetChildren())
        {
            if (child is NConfigCollapsibleSection section &&
                section.Name.ToString().EndsWith(InitialAncientSectionName, StringComparison.Ordinal))
            {
                return section.ContentContainer;
            }
        }

        return null;
    }

    /// <summary>涅奥、哆来咪、稗田阿求全部不可用时才显示警告。</summary>
    private static void RefreshAct1AncientBanWarning(Control row)
    {
        if (GodotObject.IsInstanceValid(row))
        {
            row.Visible = BanNeow && BanDoremySweet && BanHiedaNoAkyuu && BanKawashiroNitori;
        }
    }
}