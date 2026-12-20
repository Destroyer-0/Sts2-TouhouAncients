using System;
using System.Collections.Generic;
using System.Text;
using Godot;

namespace TouhouAncients.Scripts.Background;

/// <summary>纯狐背景与海面倒影调试预览场景：Godot 编辑器 F6 运行即可实时预览一/二阶段与倒影参数。</summary>
public partial class NJunkoBackgroundPreview : Control
{
    private const string PhaseOneJunkoPath = "res://images/sprite/junko/junko2.png";
    private const string PhaseTwoJunkoPath = "res://images/sprite/junko/junko1.png";
    private const double ReimuFrameInterval = 1.0 / 8.0;

    private Control? _bg;
    private ShaderMaterial? _visualMat;
    private ShaderMaterial? _reflMat;
    private GpuParticles2D? _cosmicDust;
    private JunkoSeaReflectionController? _controller;

    private Sprite2D? _playerSprite;
    private Sprite2D? _junkoSprite;
    private Texture2D? _junkoPhaseOneTex;
    private Texture2D? _junkoPhaseTwoTex;

    private PanelContainer? _panel;
    private Label? _statusLabel;
    private HSlider? _phaseSlider;
    private Label? _phaseValueLabel;

    private readonly List<Action> _syncUiCallbacks = new();
    private readonly Dictionary<string, float> _visualDefaults = new();
    private readonly Dictionary<string, float> _reflDefaults = new();

    private const int PreviewProtectionSlots = 4;
    private bool _phaseTwoTarget;
    private int _previewProtectionLayers = PreviewProtectionSlots;
    private double _reimuAnimTimer;

    private static readonly (string Key, string Label, float Min, float Max, float Step)[] VisualSliders =
    [
        ("overall_intensity", "总强度", 0.0f, 2.0f, 0.05f),
        ("sheen_strength", "星光流光", 0.0f, 1.2f, 0.02f),
        ("flow_speed", "流光速度", 0.0f, 1.0f, 0.02f),
        ("star_twinkle_strength", "星点闪烁", 0.0f, 1.5f, 0.05f),
        ("water_ripple_strength", "海面波纹", 0.0f, 0.02f, 0.0005f),
        ("water_glint_strength", "海面碎光", 0.0f, 1.2f, 0.02f),
        ("phase_two_color_strength", "二阶段染色", 0.0f, 1.0f, 0.02f),
        ("phase_two_distort_strength", "二阶段扰动", 0.0f, 0.015f, 0.0005f),
    ];

    private static readonly (string Key, string Label, float Min, float Max, float Step)[] ReflSliders =
    [
        ("reflection_opacity", "倒影透明度", 0.0f, 1.0f, 0.02f),
        ("fade_start", "淡出起点", 0.0f, 1.0f, 0.02f),
        ("fade_end", "淡出终点", 0.05f, 1.0f, 0.02f),
        ("fade_power", "淡出曲线", 0.3f, 3.0f, 0.05f),
        ("vertical_scale", "纵向比例", 0.3f, 1.5f, 0.02f),
        ("player_axis_offset", "玩家轴偏移", -0.2f, 0.2f, 0.005f),
        ("enemy_axis_offset", "纯狐轴偏移", -0.2f, 0.2f, 0.005f),
        ("ripple_strength", "倒影波纹", 0.0f, 0.03f, 0.0005f),
        ("phase_two_blood_strength", "二阶段血染", 0.0f, 1.0f, 0.02f),
        ("phase_two_distort_strength", "二阶段抖动", 0.0f, 0.03f, 0.0005f),
        ("phase_two_opacity_boost", "二阶段显影", 0.5f, 2.0f, 0.05f),
    ];

    public override void _Ready()
    {
        _bg = GetNodeOrNull<Control>("Stage/BgCenter/JunkoBackground");
        _visualMat = _bg?.GetNodeOrNull<CanvasItem>("Visual")?.Material as ShaderMaterial;
        _reflMat = _bg?.GetNodeOrNull<CanvasItem>("SeaReflection")?.Material as ShaderMaterial;
        _cosmicDust = _bg?.GetNodeOrNull<GpuParticles2D>("CosmicDust");
        _controller = _bg?.GetNodeOrNull<JunkoSeaReflectionController>("SeaReflectionController");

        Node? playerDummy = GetNodeOrNull("Stage/Actors/PlayerDummy");
        _playerSprite = playerDummy?.GetNodeOrNull<Sprite2D>("Visuals");
        Node2D? playerFoot = playerDummy?.GetNodeOrNull<Node2D>("FootMarker");

        Node? junkoDummy = GetNodeOrNull("Stage/Actors/JunkoDummy");
        _junkoSprite = junkoDummy?.GetNodeOrNull<Sprite2D>("Visuals");
        Node2D? junkoFoot = junkoDummy?.GetNodeOrNull<Node2D>("FootMarker") ?? junkoDummy as Node2D;

        _junkoPhaseOneTex = ResourceLoader.Load<Texture2D>(PhaseOneJunkoPath);
        _junkoPhaseTwoTex = ResourceLoader.Load<Texture2D>(PhaseTwoJunkoPath);

        _controller?.SetPreviewTargets(_playerSprite, playerFoot, _junkoSprite, junkoFoot);
        _controller?.SetProtectionSlots(PreviewProtectionSlots);

        SnapshotDefaults(_visualMat, VisualSliders, _visualDefaults);
        SnapshotDefaults(_reflMat, ReflSliders, _reflDefaults);

        BuildControlPanel();
        SyncAllUi();
    }

    public override void _Process(double delta)
    {
        // 播放左侧灵梦占位帧动画，方便直观检验倒影的实时同步
        if (_playerSprite != null && _playerSprite.Hframes > 1)
        {
            _reimuAnimTimer += delta;
            if (_reimuAnimTimer >= ReimuFrameInterval)
            {
                _reimuAnimTimer -= ReimuFrameInterval;
                _playerSprite.Frame = (_playerSprite.Frame + 1) % _playerSprite.Hframes;
            }
        }

        if (_controller != null && _phaseSlider != null && _phaseValueLabel != null)
        {
            float mix = _controller.CurrentPhaseTwoMix;
            _phaseSlider.SetValueNoSignal(mix);
            _phaseValueLabel.Text = $"{mix:0.00}";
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
            case Key.H:
                if (_panel != null) _panel.Visible = !_panel.Visible;
                break;
            case Key.P:
                TogglePhaseTwo();
                break;
            case Key.D:
                if (_cosmicDust != null)
                {
                    _cosmicDust.Visible = !_cosmicDust.Visible;
                    SyncAllUi();
                }
                break;
            case Key.R:
                ResetDefaults();
                break;
        }
    }

    private void TogglePhaseTwo()
    {
        _phaseTwoTarget = !_phaseTwoTarget;
        _controller?.TransitionToPhaseTwo(_phaseTwoTarget ? 1f : 0f);
        UpdateJunkoSprite(_phaseTwoTarget);
        SyncAllUi();
        ShowStatus(_phaseTwoTarget ? "正在平滑切换至二阶段（狂气紫红 + 血红倒影）" : "正在平滑切回一阶段");
    }

    private void UpdateJunkoSprite(bool phaseTwo)
    {
        if (_junkoSprite == null)
        {
            return;
        }

        Texture2D? tex = phaseTwo ? _junkoPhaseTwoTex : _junkoPhaseOneTex;
        if (tex != null)
        {
            _junkoSprite.Texture = tex;
        }
        _junkoSprite.FlipH = !phaseTwo;
    }

    private void ResetDefaults()
    {
        RestoreDefaults(_visualMat, _visualDefaults);
        RestoreDefaults(_reflMat, _reflDefaults);
        _phaseTwoTarget = false;
        _previewProtectionLayers = PreviewProtectionSlots;
        _controller?.SetPhaseTwoMixImmediate(0f);
        _controller?.ResetProtection();
        _controller?.SetProtectionSlots(PreviewProtectionSlots);
        _controller?.SetSeaMadnessImmediate(0f);
        if (_controller != null)
        {
            _controller.Enabled = true;
            _controller.ReflectPlayers = true;
            _controller.ReflectEnemies = true;
        }
        if (_cosmicDust != null) _cosmicDust.Visible = true;
        UpdateJunkoSprite(false);
        SyncAllUi();
        ShowStatus("已重置为场景默认参数");
    }

    private void BuildControlPanel()
    {
        _panel = new PanelContainer
        {
            Position = new Vector2(18, 18),
            CustomMinimumSize = new Vector2(360, 0),
            ZIndex = 20,
        };
        var style = new StyleBoxFlat
        {
            BgColor = new Color(0.05f, 0.04f, 0.09f, 0.84f),
            CornerRadiusTopLeft = 8,
            CornerRadiusTopRight = 8,
            CornerRadiusBottomLeft = 8,
            CornerRadiusBottomRight = 8,
            ContentMarginLeft = 14,
            ContentMarginRight = 14,
            ContentMarginTop = 10,
            ContentMarginBottom = 10,
        };
        _panel.AddThemeStyleboxOverride("panel", style);
        AddChild(_panel);

        var scroll = new ScrollContainer
        {
            CustomMinimumSize = new Vector2(336, 920),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        };
        _panel.AddChild(scroll);

        var root = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        root.AddThemeConstantOverride("separation", 6);
        scroll.AddChild(root);

        var title = new Label { Text = "Junko 背景预览（H 显隐 / P 切阶段 / D 粒子 / R 重置）" };
        title.AddThemeFontSizeOverride("font_size", 14);
        title.AddThemeColorOverride("font_color", new Color(1.0f, 0.72f, 0.92f));
        root.AddChild(title);

        AddSectionHeader(root, "阶段与图层开关");

        var phaseBtn = new Button { Text = "切换二阶段 (P)" };
        phaseBtn.Pressed += TogglePhaseTwo;
        _syncUiCallbacks.Add(() => phaseBtn.Text = _phaseTwoTarget ? "切回一阶段 (P)" : "平滑切换二阶段 (P)");
        root.AddChild(phaseBtn);

        (_phaseSlider, _phaseValueLabel) = AddSliderRow(root, "二阶段进度", 0.0f, 1.0f, 0.01f,
            () => _controller?.CurrentPhaseTwoMix ?? 0f,
            v =>
            {
                _controller?.SetPhaseTwoMixImmediate(v);
                _phaseTwoTarget = v >= 0.5f;
                UpdateJunkoSprite(_phaseTwoTarget);
            });

        AddSliderRow(root, "绀珠悯悼层", 0.0f, PreviewProtectionSlots, 1.0f,
            () => _previewProtectionLayers,
            v =>
            {
                _previewProtectionLayers = Mathf.RoundToInt(v);
                _controller?.SetProtectionSlots(PreviewProtectionSlots);
                _controller?.SetProtectionRemaining(_previewProtectionLayers);
            });

        var toggleRow = new HBoxContainer();
        toggleRow.AddThemeConstantOverride("separation", 12);
        root.AddChild(toggleRow);

        var dustCheck = new CheckBox { Text = "星尘粒子 (D)" };
        dustCheck.Toggled += on => { if (_cosmicDust != null) _cosmicDust.Visible = on; };
        _syncUiCallbacks.Add(() => dustCheck.SetPressedNoSignal(_cosmicDust?.Visible ?? false));
        toggleRow.AddChild(dustCheck);

        var reflCheck = new CheckBox { Text = "海面倒影" };
        reflCheck.Toggled += on => { if (_controller != null) _controller.Enabled = on; };
        _syncUiCallbacks.Add(() => reflCheck.SetPressedNoSignal(_controller?.Enabled ?? false));
        toggleRow.AddChild(reflCheck);

        var actorRow = new HBoxContainer();
        actorRow.AddThemeConstantOverride("separation", 12);
        root.AddChild(actorRow);

        var playerReflCheck = new CheckBox { Text = "倒映玩家" };
        playerReflCheck.Toggled += on => { if (_controller != null) _controller.ReflectPlayers = on; };
        _syncUiCallbacks.Add(() => playerReflCheck.SetPressedNoSignal(_controller?.ReflectPlayers ?? false));
        actorRow.AddChild(playerReflCheck);

        var enemyReflCheck = new CheckBox { Text = "倒映纯狐" };
        enemyReflCheck.Toggled += on => { if (_controller != null) _controller.ReflectEnemies = on; };
        _syncUiCallbacks.Add(() => enemyReflCheck.SetPressedNoSignal(_controller?.ReflectEnemies ?? false));
        actorRow.AddChild(enemyReflCheck);

        AddSectionHeader(root, "海面倒影（SeaReflection）");
        foreach (var (key, label, min, max, step) in ReflSliders)
        {
            string k = key;
            AddSliderRow(root, label, min, max, step,
                () => GetFloatParam(_reflMat, k),
                v => _reflMat?.SetShaderParameter(k, v));
        }

        AddSectionHeader(root, "天穹星光（Visual）");
        foreach (var (key, label, min, max, step) in VisualSliders)
        {
            string k = key;
            AddSliderRow(root, label, min, max, step,
                () => GetFloatParam(_visualMat, k),
                v => _visualMat?.SetShaderParameter(k, v));
        }

        root.AddChild(new HSeparator());
        var btnRow = new HBoxContainer();
        btnRow.AddThemeConstantOverride("separation", 8);
        root.AddChild(btnRow);

        var resetBtn = new Button { Text = "重置 (R)", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        resetBtn.Pressed += ResetDefaults;
        btnRow.AddChild(resetBtn);

        var copyBtn = new Button { Text = "复制参数", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        copyBtn.Pressed += CopyParameters;
        btnRow.AddChild(copyBtn);

        _statusLabel = new Label { Text = "" };
        _statusLabel.AddThemeFontSizeOverride("font_size", 12);
        _statusLabel.AddThemeColorOverride("font_color", new Color(0.60f, 0.95f, 0.72f));
        root.AddChild(_statusLabel);
    }

    private void AddSectionHeader(VBoxContainer parent, string text)
    {
        parent.AddChild(new HSeparator());
        var label = new Label { Text = text };
        label.AddThemeFontSizeOverride("font_size", 13);
        label.AddThemeColorOverride("font_color", new Color(0.75f, 0.88f, 1.0f));
        parent.AddChild(label);
    }

    private (HSlider Slider, Label ValueLabel) AddSliderRow(
        VBoxContainer parent,
        string name,
        float min,
        float max,
        float step,
        Func<float> getter,
        Action<float> setter)
    {
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 6);
        parent.AddChild(row);

        row.AddChild(new Label
        {
            Text = name,
            CustomMinimumSize = new Vector2(84, 0),
        });

        var slider = new HSlider
        {
            MinValue = min,
            MaxValue = max,
            Step = step,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
        };
        row.AddChild(slider);

        var valLabel = new Label
        {
            CustomMinimumSize = new Vector2(54, 0),
            HorizontalAlignment = HorizontalAlignment.Right,
        };
        row.AddChild(valLabel);

        string fmt = step < 0.005f ? "0.####" : "0.##";
        void UpdateLabel(float v) => valLabel.Text = v.ToString(fmt);

        slider.ValueChanged += v =>
        {
            float fv = (float)v;
            setter(fv);
            UpdateLabel(fv);
        };

        _syncUiCallbacks.Add(() =>
        {
            float v = getter();
            slider.SetValueNoSignal(v);
            UpdateLabel(v);
        });

        return (slider, valLabel);
    }

    private void SyncAllUi()
    {
        foreach (Action cb in _syncUiCallbacks)
        {
            cb();
        }
    }

    private void CopyParameters()
    {
        var sb = new StringBuilder();
        sb.AppendLine("[Visual]");
        foreach (var (key, _, _, _, _) in VisualSliders)
        {
            sb.AppendLine($"shader_parameter/{key} = {GetFloatParam(_visualMat, key):0.####}");
        }
        sb.AppendLine("[SeaReflection]");
        foreach (var (key, _, _, _, _) in ReflSliders)
        {
            sb.AppendLine($"shader_parameter/{key} = {GetFloatParam(_reflMat, key):0.####}");
        }

        string text = sb.ToString();
        DisplayServer.ClipboardSet(text);
        GD.Print("[JunkoBackgroundPreview]\n" + text);
        ShowStatus("参数已复制到剪贴板并打印到输出面板");
    }

    private static void SnapshotDefaults(
        ShaderMaterial? mat,
        (string Key, string Label, float Min, float Max, float Step)[] defs,
        Dictionary<string, float> target)
    {
        target.Clear();
        if (mat == null) return;
        foreach (var (key, _, _, _, _) in defs)
        {
            target[key] = GetFloatParam(mat, key);
        }
    }

    private static void RestoreDefaults(ShaderMaterial? mat, Dictionary<string, float> defaults)
    {
        if (mat == null) return;
        foreach (var (key, value) in defaults)
        {
            mat.SetShaderParameter(key, value);
        }
    }

    private static float GetFloatParam(ShaderMaterial? mat, string key)
    {
        if (mat == null) return 0f;
        Variant v = mat.GetShaderParameter(key);
        return v.VariantType switch
        {
            Variant.Type.Float => (float)v,
            Variant.Type.Int => (int)v,
            _ => 0f,
        };
    }

    private void ShowStatus(string text)
    {
        if (_statusLabel != null)
        {
            _statusLabel.Text = text;
        }
    }
}
