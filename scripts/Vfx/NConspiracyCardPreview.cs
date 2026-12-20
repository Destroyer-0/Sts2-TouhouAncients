using Godot;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 「阴谋」卡面 overlay 与「蜃楼」6 级背景数字化滤镜预览（F6 运行）。
/// </summary>
public partial class NConspiracyCardPreview : Control
{
    private const string HintBase =
        "阴谋 overlay（1/2/3 预设  G 扭曲  O 外雾  H 全息  B 卡面  C 显隐卡牌  P 显隐角色  L 接管全息  Space/R 重播）\n"
        + "蜃楼滤镜（F1~F6 或 Q/E 切 0~6 层  0 关闭  M 播0→1扩散  F 播淡出  T 切背景图）";

    private static readonly Vector2 PreviewFeetUv = new(0.28f, 0.72f);

    private static readonly StringName ParamRingCenter = new("ring_center");
    private static readonly StringName ParamAspect = new("aspect");
    private static readonly StringName ParamRingRadius = new("ring_radius");
    private static readonly StringName ParamRingEdgeAlpha = new("ring_edge_alpha");
    private static readonly StringName ParamEffectStrength = new("effect_strength");
    private static readonly StringName ParamTintStrength = new("tint_strength");
    private static readonly StringName ParamPatternDensity = new("pattern_density");
    private static readonly StringName ParamGlossBoost = new("gloss_boost");
    private static readonly StringName ParamMirageDistort = new("mirage_distort");
    private static readonly StringName ParamFadeAlpha = new("fade_alpha");
    private static readonly StringName ParamHoloMix = new("holo_mix");

    private readonly string[] _presetNames = { "默认", "全息强化", "海市蜃楼" };

    private ColorRect? _hologram;
    private ColorRect? _outer;
    private ShaderMaterial? _holoMat;
    private ShaderMaterial? _outerMat;
    private Control? _face;
    private Control? _layout;
    private Label? _hint;
    private Label? _presetLabel;

    private TextureRect? _bgImage;
    private ColorRect? _mirageRect;
    private ShaderMaterial? _mirageMat;
    private CanvasGroup? _characterSample;
    private ShaderMaterial? _outlineMat;
    private readonly Button[] _levelButtons = new Button[NMirageDigitalBgVfx.MaxLevel + 1];

    private int _preset;
    private bool _distortOn = true;
    private bool _outerOn = true;
    private bool _holoOn = true;
    private bool _faceOn = true;
    private bool _cardsVisible = true;
    private bool _charVisible = true;
    private bool _bgImageOn = true;

    private int _mirageLevel = 1;
    private NMirageDigitalBgVfx.LevelParams _currentMirage;
    private NMirageDigitalBgVfx.LevelParams _fromMirage;
    private NMirageDigitalBgVfx.LevelParams _targetMirage;
    private float _mirageElapsed;
    private float _mirageDuration;

    private bool _expanding;
    private float _expandElapsed;
    private float _expandProgress = 1f;
    private float _maxRadius = 2.2f;

    private bool _takeoverHoloOn;
    private float _holoCurrent;
    private float _holoFrom;
    private float _holoTarget;
    private float _holoElapsed;
    private float _holoDuration;

    public override void _Ready()
    {
        _hologram = GetNodeOrNull<ColorRect>("Layout/EffectColumn/Card/Overlay/Hologram");
        _outer = GetNodeOrNull<ColorRect>("Layout/EffectColumn/Card/Overlay/SmokeOuter");
        _face = GetNodeOrNull<Control>("Layout/EffectColumn/Card/Face");
        _layout = GetNodeOrNull<Control>("Layout");
        _hint = GetNodeOrNull<Label>("Hint");
        _presetLabel = GetNodeOrNull<Label>("PresetLabel");
        _bgImage = GetNodeOrNull<TextureRect>("BackgroundImage");
        _mirageRect = GetNodeOrNull<ColorRect>("MirageDigitalFilter");
        _characterSample = GetNodeOrNull<CanvasGroup>("CharacterSample");

        _holoMat = _hologram?.Material as ShaderMaterial;
        _outerMat = _outer?.Material as ShaderMaterial;
        _mirageMat = _mirageRect?.Material as ShaderMaterial;
        _outlineMat = _characterSample?.Material as ShaderMaterial;

        BuildMirageToolbar();
        ApplyPreset(0);
        SetMirageLevelImmediate(1);
    }

    public override void _Process(double delta)
    {
        if (_mirageMat == null || !GodotObject.IsInstanceValid(_mirageMat)) return;

        Vector2 screen = GetViewportRect().Size;
        if (screen.X > 1f && screen.Y > 1f)
        {
            _mirageMat.SetShaderParameter(ParamAspect, screen.X / screen.Y);
        }

        float dt = (float)delta;
        if (_expanding)
        {
            _expandElapsed += dt;
            float t = Mathf.Clamp(_expandElapsed / NMirageDigitalBgVfx.ExpandSeconds, 0f, 1f);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            _expandProgress = eased;
            float radius = Mathf.Lerp(0f, _maxRadius, eased);
            float edgeAlpha = t < 0.75f ? 1f : 1f - (t - 0.75f) / 0.25f;
            _mirageMat.SetShaderParameter(ParamRingRadius, radius);
            _mirageMat.SetShaderParameter(ParamRingEdgeAlpha, Mathf.Clamp(edgeAlpha, 0f, 1f));
            SyncOutlinePreview();
            if (t >= 1f)
            {
                _expanding = false;
                _expandProgress = 1f;
                _mirageMat.SetShaderParameter(ParamRingEdgeAlpha, 0f);
                SyncOutlinePreview();
            }
        }

        if (_mirageDuration > 0f)
        {
            _mirageElapsed += dt;
            float t = Mathf.Clamp(_mirageElapsed / _mirageDuration, 0f, 1f);
            float smooth = t * t * (3f - 2f * t);
            _currentMirage = NMirageDigitalBgVfx.LevelParams.Lerp(_fromMirage, _targetMirage, smooth);
            ApplyMirageParams(_currentMirage);

            if (t >= 1f)
            {
                _mirageDuration = 0f;
                if (_mirageLevel == 0 && _mirageRect != null)
                {
                    _mirageRect.Visible = false;
                }
            }
        }

        if (_holoDuration > 0f)
        {
            _holoElapsed += dt;
            float t = Mathf.Clamp(_holoElapsed / _holoDuration, 0f, 1f);
            float smooth = t * t * (3f - 2f * t);
            _holoCurrent = Mathf.Lerp(_holoFrom, _holoTarget, smooth);
            if (t >= 1f)
            {
                _holoCurrent = _holoTarget;
                _holoDuration = 0f;
            }

            SyncOutlinePreview();
        }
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
            case Key.C:
                _cardsVisible = !_cardsVisible;
                if (_layout != null) _layout.Visible = _cardsVisible;
                UpdateHint();
                break;
            case Key.P:
                _charVisible = !_charVisible;
                if (_characterSample != null) _characterSample.Visible = _charVisible;
                UpdateHint();
                break;
            case Key.L:
                ToggleTakeoverHoloPreview();
                break;
            case Key.T:
                ToggleBackgroundImage();
                break;
            case Key.Key0:
                TransitionMirageLevel(0, NMirageDigitalBgVfx.FadeOutSeconds);
                break;
            case Key.F1:
                TransitionMirageLevel(1, NMirageDigitalBgVfx.LevelTransitionSeconds);
                break;
            case Key.F2:
                TransitionMirageLevel(2, NMirageDigitalBgVfx.LevelTransitionSeconds);
                break;
            case Key.F3:
                TransitionMirageLevel(3, NMirageDigitalBgVfx.LevelTransitionSeconds);
                break;
            case Key.F4:
                TransitionMirageLevel(4, NMirageDigitalBgVfx.LevelTransitionSeconds);
                break;
            case Key.F5:
                TransitionMirageLevel(5, NMirageDigitalBgVfx.LevelTransitionSeconds);
                break;
            case Key.F6:
                TransitionMirageLevel(6, NMirageDigitalBgVfx.LevelTransitionSeconds);
                break;
            case Key.Q or Key.Left:
                TransitionMirageLevel(Mathf.Max(0, _mirageLevel - 1), NMirageDigitalBgVfx.LevelTransitionSeconds);
                break;
            case Key.E or Key.Right:
                TransitionMirageLevel(Mathf.Min(NMirageDigitalBgVfx.MaxLevel, _mirageLevel + 1), NMirageDigitalBgVfx.LevelTransitionSeconds);
                break;
            case Key.M:
                PlayExpandPreview();
                break;
            case Key.F:
                PlayFadeOutPreview();
                break;
            case Key.Space or Key.R:
                GetTree().ReloadCurrentScene();
                break;
        }
    }

    private void BuildMirageToolbar()
    {
        var panel = new PanelContainer
        {
            Name = "MirageToolbar",
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 1f,
            AnchorBottom = 1f,
            OffsetLeft = -680f,
            OffsetRight = 680f,
            OffsetTop = -84f,
            OffsetBottom = -20f,
        };
        var row = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
        };
        row.AddThemeConstantOverride("separation", 8);
        panel.AddChild(row);

        for (int lv = 0; lv <= NMirageDigitalBgVfx.MaxLevel; lv++)
        {
            int captured = lv;
            var btn = new Button
            {
                Text = lv switch
                {
                    0 => "0 关",
                    1 => "1层(25%)",
                    6 => "6层(高光)",
                    _ => $"{lv}层",
                },
                CustomMinimumSize = new Vector2(88f, 40f),
                FocusMode = FocusModeEnum.None,
            };
            btn.Pressed += () => TransitionMirageLevel(captured,
                captured == 0 ? NMirageDigitalBgVfx.FadeOutSeconds : NMirageDigitalBgVfx.LevelTransitionSeconds);
            row.AddChild(btn);
            _levelButtons[lv] = btn;
        }

        AddActionButton(row, "0→1扩散(M)", PlayExpandPreview);
        AddActionButton(row, "淡出消失(F)", PlayFadeOutPreview);
        AddActionButton(row, "切背景图(T)", ToggleBackgroundImage);
        AddActionButton(row, "显隐卡牌(C)", () =>
        {
            _cardsVisible = !_cardsVisible;
            if (_layout != null) _layout.Visible = _cardsVisible;
            UpdateHint();
        });
        AddActionButton(row, "显隐角色(P)", () =>
        {
            _charVisible = !_charVisible;
            if (_characterSample != null) _characterSample.Visible = _charVisible;
            UpdateHint();
        });
        AddActionButton(row, "接管全息(L)", ToggleTakeoverHoloPreview);

        AddChild(panel);
    }

    private static void AddActionButton(HBoxContainer row, string text, System.Action onPressed)
    {
        var btn = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(106f, 40f),
            FocusMode = FocusModeEnum.None,
        };
        btn.Pressed += onPressed;
        row.AddChild(btn);
    }

    private void SetMirageLevelImmediate(int level)
    {
        _mirageLevel = Mathf.Clamp(level, 0, NMirageDigitalBgVfx.MaxLevel);
        _expanding = false;
        _mirageDuration = 0f;
        _currentMirage = NMirageDigitalBgVfx.GetPreset(_mirageLevel);
        _fromMirage = _currentMirage;
        _targetMirage = _currentMirage;

        if (_mirageRect != null)
        {
            _mirageRect.Visible = _mirageLevel > 0;
        }

        if (_mirageMat != null)
        {
            NMirageDigitalBgVfx.ApplyPresetToMaterial(_mirageMat, _mirageLevel);
        }

        _expandProgress = 1f;
        SyncOutlinePreview();
        UpdateHint();
    }

    private void TransitionMirageLevel(int level, float duration)
    {
        int clamped = Mathf.Clamp(level, 0, NMirageDigitalBgVfx.MaxLevel);
        int previous = _mirageLevel;
        _mirageLevel = clamped;

        if (previous == 0 && clamped == 1)
        {
            PlayExpandPreview();
            return;
        }

        _expanding = false;
        if (_mirageRect != null && clamped > 0)
        {
            _mirageRect.Visible = true;
        }

        if (_mirageMat != null)
        {
            _mirageMat.SetShaderParameter(ParamRingRadius, 2.5f);
            _mirageMat.SetShaderParameter(ParamRingEdgeAlpha, 0f);
        }

        _fromMirage = _currentMirage;
        _targetMirage = clamped == 0
            ? _currentMirage with { FadeAlpha = 0f }
            : NMirageDigitalBgVfx.GetPreset(clamped);
        _mirageElapsed = 0f;
        _mirageDuration = Mathf.Max(0.05f, duration);
        UpdateHint();
    }

    private void PlayExpandPreview()
    {
        _mirageLevel = 1;
        _currentMirage = NMirageDigitalBgVfx.GetPreset(1);
        _fromMirage = _currentMirage;
        _targetMirage = _currentMirage;
        _mirageDuration = 0f;

        Vector2 screen = GetViewportRect().Size;
        float aspect = screen.X / Mathf.Max(1f, screen.Y);
        _maxRadius = NMirageDigitalBgVfx.FarCornerDistance(PreviewFeetUv, aspect) + 0.08f;
        _expanding = true;
        _expandElapsed = 0f;
        _expandProgress = 0f;

        if (_mirageRect != null) _mirageRect.Visible = true;
        if (_mirageMat != null)
        {
            _mirageMat.SetShaderParameter(ParamRingCenter, PreviewFeetUv);
            _mirageMat.SetShaderParameter(ParamAspect, aspect);
            _mirageMat.SetShaderParameter(ParamRingRadius, 0f);
            _mirageMat.SetShaderParameter(ParamRingEdgeAlpha, 1f);
            ApplyMirageParams(_currentMirage);
        }

        UpdateHint();
    }

    private void PlayFadeOutPreview()
    {
        if (_mirageLevel == 0)
        {
            SetMirageLevelImmediate(NMirageDigitalBgVfx.MaxLevel);
        }

        TransitionMirageLevel(0, NMirageDigitalBgVfx.FadeOutSeconds);
    }

    private void ToggleBackgroundImage()
    {
        _bgImageOn = !_bgImageOn;
        if (_bgImage != null)
        {
            _bgImage.Visible = _bgImageOn;
        }

        UpdateHint();
    }

    private void ApplyMirageParams(NMirageDigitalBgVfx.LevelParams p)
    {
        if (_mirageMat != null && GodotObject.IsInstanceValid(_mirageMat))
        {
            _mirageMat.SetShaderParameter(ParamEffectStrength, p.EffectStrength);
            _mirageMat.SetShaderParameter(ParamTintStrength, p.TintStrength);
            _mirageMat.SetShaderParameter(ParamPatternDensity, p.PatternDensity);
            _mirageMat.SetShaderParameter(ParamGlossBoost, p.GlossBoost);
            _mirageMat.SetShaderParameter(ParamMirageDistort, p.MirageDistort);
            _mirageMat.SetShaderParameter(ParamFadeAlpha, p.FadeAlpha);
        }

        SyncOutlinePreview();
    }

    private void ToggleTakeoverHoloPreview()
    {
        _takeoverHoloOn = !_takeoverHoloOn;
        _holoFrom = _holoCurrent;
        _holoTarget = _takeoverHoloOn ? 1f : 0f;
        _holoElapsed = 0f;
        _holoDuration = NMirageCreatureFx.DefaultHoloTransitionSeconds;
        UpdateHint();
    }

    private void SyncOutlinePreview()
    {
        if (_outlineMat == null || !GodotObject.IsInstanceValid(_outlineMat)) return;
        NMirageDigitalBgVfx.ApplyOutlineParams(_outlineMat, _currentMirage, _expanding ? _expandProgress : 1f);
        _outlineMat.SetShaderParameter(ParamHoloMix, _holoCurrent);
    }

    private void ApplyPreset(int index)
    {
        _preset = index;
        switch (index)
        {
            case 1: // 全息强化：雾淡、数据流略强
                Tune(0.30f, 1.2f, 11f, 0.26f, 0.34f, 0.20f, 2.0f, 0.34f);
                break;
            case 2: // 海市蜃楼：重雾 + 强扭曲
                Tune(0.70f, 6.0f, 6f, 0.10f, 0.14f, 0.08f, 2.0f, 0.58f);
                break;
            default:
                Tune(0.50f, 2.0f, 9f, 0.18f, 0.18f, 0.12f, 2.5f, 0.40f);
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

        if (_hologram != null) _hologram.Visible = _holoOn;
        if (_outer != null) _outer.Visible = _outerOn;
        if (_face != null) _face.Visible = _faceOn;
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
                + "  扭曲 " + (_distortOn ? "开" : "关")
                + "  外雾 " + (_outerOn ? "开" : "关")
                + "  全息 " + (_holoOn ? "开" : "关")
                + "  背景图 " + (_bgImageOn ? "开" : "关");
        }

        if (_presetLabel != null)
        {
            string lvText = _mirageLevel == 0
                ? "蜃楼滤镜：关闭"
                : $"蜃楼滤镜：{_mirageLevel} 层" + (_mirageLevel == 6 ? "（高光增强）" : string.Empty);
            _presetLabel.Text = $"{_presetNames[_preset]}  |  {lvText}";
        }

        for (int i = 0; i < _levelButtons.Length; i++)
        {
            if (_levelButtons[i] != null)
            {
                _levelButtons[i].Modulate = i == _mirageLevel
                    ? new Color(0.55f, 0.95f, 1.0f, 1f)
                    : Colors.White;
            }
        }
    }
}
