using System;
using System.Collections.Generic;
using Godot;

namespace TouhouAncients.Scripts.Background;

/// <summary>
/// 尤魔背景呼吸动画调试预览场景：Godot 编辑器 F6 运行即可实时调节各层振幅、周期与相位。
/// </summary>
public partial class NYuumaBackgroundPreview : Control
{
    private const float BackgroundHeight = 392f;

    private Control? _bg;
    private YuumaBackgroundAnimator? _animator;
    private YuumaBloodHandSpawner? _handSpawner;
    private Control? _legacyVisual;
    private PanelContainer? _panel;
    private Label? _statusLabel;

    private readonly List<Action> _syncUiCallbacks = new();
    private float _previewScale = 0.75f;

    public override void _Ready()
    {
        _bg = GetNodeOrNull<Control>("Stage/YuumaBackground");
        _animator = _bg?.FindChild("BreathingAnimator", true, false) as YuumaBackgroundAnimator;
        _handSpawner = _bg?.FindChild("HandSpawner", true, false) as YuumaBloodHandSpawner;
        _legacyVisual = _bg?.GetNodeOrNull<Control>("Visual");
        if (_legacyVisual != null)
        {
            _legacyVisual.Visible = false;
        }

        ApplyPreviewScale(_previewScale);
        BuildControlPanel();
        SyncAllUi();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }

        switch (key.Keycode)
        {
            case Key.Space:
                if (_animator != null)
                {
                    _animator.Enabled = !_animator.Enabled;
                    SyncAllUi();
                }
                break;
            case Key.R:
                _animator?.ResetDefaults();
                _previewScale = 0.75f;
                ApplyPreviewScale(_previewScale);
                SyncAllUi();
                ShowStatus("已重置为默认参数");
                break;
            case Key.G:
                ToggleHands();
                break;
            case Key.H:
                if (_panel != null)
                {
                    _panel.Visible = !_panel.Visible;
                }
                break;
        }
    }

    private void ApplyPreviewScale(float scale)
    {
        if (_bg == null)
        {
            return;
        }

        _bg.Scale = new Vector2(scale, scale);
        // Layers 内部已放大 4 倍且 offset_top=1440，视觉中心大约在 (0, 500) 附近
        _bg.Position = new Vector2(0f, -500f * scale);
    }

    private void ToggleHands()
    {
        if (_handSpawner == null)
        {
            return;
        }

        if (_handSpawner.Active)
        {
            _handSpawner.StopSpawning(clearExisting: true);
            ShowStatus("已停止并清空血手动画");
        }
        else
        {
            _handSpawner.StartSpawning();
            ShowStatus("已触发 GreedMove 血手动画");
        }

        SyncAllUi();
    }

    private void BuildControlPanel()
    {
        _panel = new PanelContainer
        {
            Position = new Vector2(20, 20),
            CustomMinimumSize = new Vector2(360, 0),
        };
        var style = new StyleBoxFlat
        {
            BgColor = new Color(0.06f, 0.06f, 0.09f, 0.82f),
            CornerRadiusTopLeft = 8,
            CornerRadiusTopRight = 8,
            CornerRadiusBottomLeft = 8,
            CornerRadiusBottomRight = 8,
            ContentMarginLeft = 14,
            ContentMarginRight = 14,
            ContentMarginTop = 12,
            ContentMarginBottom = 12,
        };
        _panel.AddThemeStyleboxOverride("panel", style);
        AddChild(_panel);

        var root = new VBoxContainer();
        root.AddThemeConstantOverride("separation", 8);
        _panel.AddChild(root);

        var title = new Label { Text = "YuumaBackground 呼吸动画调参（H 显隐 / Space 暂停 / R 重置）" };
        title.AddThemeFontSizeOverride("font_size", 15);
        title.AddThemeColorOverride("font_color", new Color(1.0f, 0.85f, 0.45f));
        root.AddChild(title);

        if (_animator == null)
        {
            root.AddChild(new Label { Text = "未找到 BreathingAnimator 节点！" });
            return;
        }

        AddSectionHeader(root, "全局设置");
        AddSliderRow(root, "预览缩放", 0.3f, 2.0f, 0.05f, "×",
            () => _previewScale,
            v => { _previewScale = v; ApplyPreviewScale(v); });
        AddSliderRow(root, "全局倍速", 0.0f, 3.0f, 0.05f, "×",
            () => _animator.TimeScale,
            v => _animator.TimeScale = v);

        var toggleRow = new HBoxContainer();
        toggleRow.AddThemeConstantOverride("separation", 16);
        root.AddChild(toggleRow);

        var snapCheck = new CheckBox { Text = "像素对齐 (PixelSnap)" };
        snapCheck.Toggled += on => _animator.PixelSnap = on;
        _syncUiCallbacks.Add(() => snapCheck.SetPressedNoSignal(_animator.PixelSnap));
        toggleRow.AddChild(snapCheck);

        var legacyCheck = new CheckBox { Text = "显示旧图 Visual" };
        legacyCheck.Toggled += on =>
        {
            if (_legacyVisual != null)
            {
                _legacyVisual.Visible = on;
            }
        };
        _syncUiCallbacks.Add(() => legacyCheck.SetPressedNoSignal(_legacyVisual?.Visible ?? false));
        toggleRow.AddChild(legacyCheck);

        var handsCheck = new CheckBox { Text = "触发血手 (G / GreedMove)" };
        handsCheck.Toggled += on =>
        {
            if (_handSpawner == null)
            {
                return;
            }

            if (on)
            {
                _handSpawner.StartSpawning();
            }
            else
            {
                _handSpawner.StopSpawning(clearExisting: true);
            }
        };
        _syncUiCallbacks.Add(() => handsCheck.SetPressedNoSignal(_handSpawner?.Active ?? false));
        root.AddChild(handsCheck);

        AddLayerSection(root, "Visual2 (天空底层)",
            () => _animator.Visual2Amplitude, v => _animator.Visual2Amplitude = v,
            () => _animator.Visual2Period, v => _animator.Visual2Period = v,
            () => _animator.Visual2Phase, v => _animator.Visual2Phase = v);

        AddLayerSection(root, "Visual4 (火焰)",
            () => _animator.Visual4Amplitude, v => _animator.Visual4Amplitude = v,
            () => _animator.Visual4Period, v => _animator.Visual4Period = v,
            () => _animator.Visual4Phase, v => _animator.Visual4Phase = v);

        AddLayerSection(root, "Visual6 (顶云)",
            () => _animator.Visual6Amplitude, v => _animator.Visual6Amplitude = v,
            () => _animator.Visual6Period, v => _animator.Visual6Period = v,
            () => _animator.Visual6Phase, v => _animator.Visual6Phase = v);

        var btnRow = new HBoxContainer();
        btnRow.AddThemeConstantOverride("separation", 8);
        root.AddChild(btnRow);

        var pauseBtn = new Button { Text = "暂停", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        pauseBtn.Pressed += () =>
        {
            _animator.Enabled = !_animator.Enabled;
            SyncAllUi();
        };
        _syncUiCallbacks.Add(() => pauseBtn.Text = _animator.Enabled ? "暂停 (Space)" : "继续 (Space)");
        btnRow.AddChild(pauseBtn);

        var resetBtn = new Button { Text = "重置 (R)", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        resetBtn.Pressed += () =>
        {
            _animator.ResetDefaults();
            _previewScale = 0.75f;
            ApplyPreviewScale(_previewScale);
            SyncAllUi();
            ShowStatus("已重置为默认参数");
        };
        btnRow.AddChild(resetBtn);

        var copyBtn = new Button { Text = "复制参数", SizeFlagsHorizontal = SizeFlags.ExpandFill };
        copyBtn.Pressed += CopyParameters;
        btnRow.AddChild(copyBtn);

        _statusLabel = new Label { Text = "" };
        _statusLabel.AddThemeFontSizeOverride("font_size", 13);
        _statusLabel.AddThemeColorOverride("font_color", new Color(0.55f, 0.95f, 0.65f));
        root.AddChild(_statusLabel);
    }

    private void AddSectionHeader(VBoxContainer parent, string text)
    {
        parent.AddChild(new HSeparator());
        var label = new Label { Text = text };
        label.AddThemeFontSizeOverride("font_size", 14);
        label.AddThemeColorOverride("font_color", new Color(0.75f, 0.88f, 1.0f));
        parent.AddChild(label);
    }

    private void AddLayerSection(
        VBoxContainer parent,
        string header,
        Func<float> getAmp, Action<float> setAmp,
        Func<float> getPeriod, Action<float> setPeriod,
        Func<float> getPhase, Action<float> setPhase)
    {
        AddSectionHeader(parent, header);
        AddSliderRow(parent, "振幅", 0.0f, 12.0f, 0.1f, "px", getAmp, setAmp);
        AddSliderRow(parent, "周期", 0.5f, 12.0f, 0.1f, "s", getPeriod, setPeriod);
        AddSliderRow(parent, "相位", 0.0f, 1.0f, 0.01f, "", getPhase, setPhase);
    }

    private void AddSliderRow(
        VBoxContainer parent,
        string name,
        float min,
        float max,
        float step,
        string unit,
        Func<float> getter,
        Action<float> setter)
    {
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 8);
        parent.AddChild(row);

        var nameLabel = new Label
        {
            Text = name,
            CustomMinimumSize = new Vector2(68, 0),
        };
        row.AddChild(nameLabel);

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
            CustomMinimumSize = new Vector2(64, 0),
            HorizontalAlignment = HorizontalAlignment.Right,
        };
        row.AddChild(valLabel);

        void UpdateLabel(float v) => valLabel.Text = $"{v:0.##}{unit}";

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
        if (_animator == null)
        {
            return;
        }

        string summary =
            $"TimeScale={_animator.TimeScale:0.##}, PixelSnap={_animator.PixelSnap}\n" +
            $"Visual2: Amplitude={_animator.Visual2Amplitude:0.##}, Period={_animator.Visual2Period:0.##}, Phase={_animator.Visual2Phase:0.##}\n" +
            $"Visual4: Amplitude={_animator.Visual4Amplitude:0.##}, Period={_animator.Visual4Period:0.##}, Phase={_animator.Visual4Phase:0.##}\n" +
            $"Visual6: Amplitude={_animator.Visual6Amplitude:0.##}, Period={_animator.Visual6Period:0.##}, Phase={_animator.Visual6Phase:0.##}";

        DisplayServer.ClipboardSet(summary);
        GD.Print("[YuumaBackgroundPreview]\n" + summary);
        ShowStatus("参数已复制到剪贴板并输出到控制台");
    }

    private void ShowStatus(string text)
    {
        if (_statusLabel != null)
        {
            _statusLabel.Text = text;
        }
    }
}
