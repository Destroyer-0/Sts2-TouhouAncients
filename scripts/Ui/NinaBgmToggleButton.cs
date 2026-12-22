using Godot;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using TouhouAncients.Scripts.encounters;

namespace TouhouAncients.Scripts.Ui;

/// <summary>
/// 渡里贝子战斗的 BGM 切换按钮，挂在 watari_nina.tscn 里（encounter 的 CreateScene 会实例化它，不用 patch）。
/// 点击在默认曲与「宇宙冷漠」间切换，从头播放并同步屏幕上的曲名。
/// </summary>
public partial class NinaBgmToggleButton : TextureButton
{
    private const string LocTable = "encounters";
    private const string BgmKeySuffix = ".bgm";
    private const string YuzhouBgmKeySuffix = ".bgm_yuzhoulengmo";
    private const string TipToYuzhouSuffix = ".bgm_tip.to_yuzhoulengmo";
    private const string TipToDefaultSuffix = ".bgm_tip.to_default";
    private const string YuzhouBgmFile = "yuzhoulengmo.mp3";

    private bool _playingYuzhou;

    private string _entry = "";
    private string _defaultBgmName = "";
    private string _yuzhouBgmName = "";
    private string _defaultBgmFile = "";

    public override void _Ready()
    {
        LoadBgmTexts();
        if (_defaultBgmName.Length == 0 || _yuzhouBgmName.Length == 0)
        {
            QueueFree();
            return;
        }

        MouseEntered += ShowTip;
        MouseExited += HideTip;
        // 节点隐藏时不补发 MouseExited，不接这里 Tip 会残留
        Connect(CanvasItem.SignalName.VisibilityChanged, Callable.From(HideTip));
        Pressed += OnPressed;
    }

    private void LoadBgmTexts()
    {
        _entry = ModelDb.Encounter<WatariNinaEncounter>().Id.Entry;
        _defaultBgmName = LocString.GetIfExists(LocTable, _entry + BgmKeySuffix)?.GetFormattedText() ?? "";
        _yuzhouBgmName = LocString.GetIfExists(LocTable, _entry + YuzhouBgmKeySuffix)?.GetFormattedText() ?? "";
        _defaultBgmFile = ModelDb.Encounter<WatariNinaEncounter>().BgmFileName ?? "";
    }

    private void ShowTip()
    {
        LocString? desc = LocString.GetIfExists(LocTable,
            _entry + (_playingYuzhou ? TipToDefaultSuffix : TipToYuzhouSuffix));
        if (desc == null)
        {
            return;
        }

        desc.Add("bgmName", _defaultBgmName);
        desc.Add("bgmNameYuzhoulengmo", _yuzhouBgmName);
        // alignment 不能传 None：那样 SetFollowOwner 会把 Tip 钉在原点
        NHoverTipSet.CreateAndShow(this, new HoverTip(desc), HoverTip.GetHoverTipAlignment(this))
            ?.SetFollowOwner();
    }

    private void HideTip()
    {
        if (!IsInstanceValid(this))
        {
            return;
        }

        NHoverTipSet.Remove(this);
    }

    private void OnPressed()
    {
        _playingYuzhou = !_playingYuzhou;
        EncounterBgm.Start(_playingYuzhou ? YuzhouBgmFile : _defaultBgmFile);
        TouhouAncientEncounterBgmNamePatch.SetBgmName(_playingYuzhou ? _yuzhouBgmName : _defaultBgmName);
    }
}
