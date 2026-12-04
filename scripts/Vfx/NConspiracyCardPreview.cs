using Godot;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 「阴谋」卡面 overlay 预览：Godot 编辑器 F6 运行本场景即可左右对比。
/// 左为无 overlay 的对照卡面，右为挂了 conspiracy 的卡面；数字键切参数预设。
/// </summary>
public partial class NConspiracyCardPreview : Control
{
    private const string HintBase = "阴谋 overlay 预览（1/2/3 切参数预设　G 扭曲　O 卡外烟雾　H 全息层　B 卡面　Space/R 重播）";

    private readonly string[] _presetNames = { "默认", "全息强化", "海市蜃楼" };

    private ColorRect? _hologram;
    private ColorRect? _outer;
    private ShaderMaterial? _holoMat;
    private ShaderMaterial? _outerMat;
    private Control? _face;
    private Label? _hint;
    private Label? _presetLabel;

    private int _preset;
    private bool _distortOn = true;
    private bool _outerOn = true;
    private bool _holoOn = true;
    private bool _faceOn = true;

    public override void _Ready()
    {
        _hologram = GetNodeOrNull<ColorRect>("Layout/EffectColumn/Card/Overlay/Hologram");
        _outer = GetNodeOrNull<ColorRect>("Layout/EffectColumn/Card/Overlay/SmokeOuter");
        _face = GetNodeOrNull<Control>("Layout/EffectColumn/Card/Face");
        _hint = GetNodeOrNull<Label>("Hint");
        _presetLabel = GetNodeOrNull<Label>("PresetLabel");
        _holoMat = _hologram?.Material as ShaderMaterial;
        _outerMat = _outer?.Material as ShaderMaterial;

        ApplyPreset(0);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }

        switch (key.Keycode)
        {
            case Key.Key1:
                ApplyPreset(0);
                break;
            case Key.Key2:
                ApplyPreset(1);
                break;
            case Key.Key3:
                ApplyPreset(2);
                break;
            case Key.G:
                _distortOn = !_distortOn;
                ApplyPreset(_preset);
                break;
            case Key.O:
                _outerOn = !_outerOn;
                ApplyPreset(_preset);
                break;
            case Key.H:
                _holoOn = !_holoOn;
                ApplyPreset(_preset);
                break;
            case Key.B:
                _faceOn = !_faceOn;
                ApplyPreset(_preset);
                break;
            case Key.Space or Key.R:
                GetTree().ReloadCurrentScene();
                break;
        }
    }

    private void ApplyPreset(int index)
    {
        _preset = index;
        switch (index)
        {
            case 1: // 全息强化：雾淡、数据流密
                Tune(0.30f, 1.2f, 11f, 0.30f, 0.72f, 0.46f, 2.0f, 0.34f);
                break;
            case 2: // 海市蜃楼：重雾 + 强扭曲
                Tune(0.70f, 6.0f, 6f, 0.10f, 0.30f, 0.20f, 2.0f, 0.58f);
                break;
            default:
                Tune(0.50f, 2.0f, 9f, 0.18f, 0.45f, 0.28f, 2.5f, 0.40f);
                break;
        }

        UpdateHint();
    }

    /// <summary>一次写入整套参数，避免三处分支各写一遍。</summary>
    private void Tune(
        float smokeAlpha, float distortStrength, float distortScale,
        float scanAlpha, float streamAlpha, float blockAlpha,
        float edgeWidth, float outerAlpha)
    {
        SetHolo("smoke_alpha", smokeAlpha);
        SetHolo("distort_strength", _distortOn ? distortStrength : 0f);
        SetHolo("distort_scale", distortScale);
        SetHolo("scan_alpha", scanAlpha);
        SetHolo("stream_alpha", streamAlpha);
        SetHolo("block_alpha", blockAlpha);
        SetHolo("edge_width", edgeWidth);
        SetOuter("outer_alpha", outerAlpha);

        if (_hologram != null)
        {
            _hologram.Visible = _holoOn;
        }

        if (_outer != null)
        {
            _outer.Visible = _outerOn;
        }

        if (_face != null)
        {
            _face.Visible = _faceOn;
        }
    }

    private void SetHolo(string parameter, float value)
    {
        _holoMat?.SetShaderParameter(parameter, value);
    }

    private void SetOuter(string parameter, float value)
    {
        _outerMat?.SetShaderParameter(parameter, value);
    }

    private void UpdateHint()
    {
        if (_hint != null)
        {
            _hint.Text = HintBase + "\n当前预设：" + _presetNames[_preset]
                + "　扭曲 " + (_distortOn ? "开" : "关")
                + "　卡外烟雾 " + (_outerOn ? "开" : "关")
                + "　全息层 " + (_holoOn ? "开" : "关");
        }

        if (_presetLabel != null)
        {
            _presetLabel.Text = _presetNames[_preset];
        }
    }
}
