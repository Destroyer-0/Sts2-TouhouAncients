using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Helpers;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 未名妖魔变身特效预览：在 Godot 编辑器里 F6 运行即可循环查看黑雾与故障切片变身效果。
/// </summary>
public partial class NNamelessYoukaiPreview : Node2D
{
    private const float TargetHeight = 270f;
    private const string HintBaseText = "未名妖魔 变身特效预览（模拟选牌持续变身 → 选牌结束延时复原并晕开）\n空格 / R 重播　E 模拟选牌结束　P 暂停定格　B 切换深/浅背景　↑ / ↓ 调整角色缩放";

    private sealed record PreviewVisualSpec(string Path, int FrameCount, int FrameWidth, int FrameHeight, float Fps);

    private static readonly PreviewVisualSpec HostSpec =
        new("res://images/sprite/reimu/spell_musou_a1-strip.png", 4, 128, 128, 8f);

    private static readonly PreviewVisualSpec[] DisguiseSpecs =
    [
        new("res://images/sprite/marisa/stand.png", 6, 128, 128, 8f),
        new("res://images/sprite/joon/stand.png", 7, 160, 160, 8f),
        new("res://images/sprite/shion/stand.png", 8, 160, 160, 8f),
        new("res://images/sprite/seija/seija.png", 1, 0, 0, 0f),
        new("res://images/sprite/medicine/medicine.png", 1, 0, 0, 0f),
    ];

    [Export] public float HoldSeconds { get; set; } = 1.2f;
    [Export] public float LoopDelaySeconds { get; set; } = 0.85f;
    [Export] public float PreviewScale { get; set; } = 1f;

    private ColorRect? _background;
    private Label? _hint;
    private Node2D? _playerRoot;
    private Node2D? _hostVisual;
    private NNamelessYoukaiMorphVfx? _current;
    private bool _paused;
    private bool _lightBg;
    private int _playGeneration;

    public override void _Ready()
    {
        _background = GetNode<ColorRect>("Background");
        _hint = GetNode<Label>("Hint");
        _playerRoot = GetNode<Node2D>("PlayerRoot");
        _hostVisual = BuildVisualNode(HostSpec, PreviewScale);
        if (_hostVisual != null)
        {
            _playerRoot.AddChild(_hostVisual);
        }

        UpdateHintText();
        StartPlay();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;

        switch (key.Keycode)
        {
            case Key.Space or Key.R:
                _paused = false;
                UpdateHintText();
                StartPlay();
                break;
            case Key.E:
                _current?.Release();
                break;
            case Key.P:
                _paused = !_paused;
                if (_current != null && GodotObject.IsInstanceValid(_current))
                {
                    _current.Paused = _paused;
                }
                UpdateHintText();
                break;
            case Key.B:
                _lightBg = !_lightBg;
                if (_background != null)
                {
                    _background.Color = _lightBg
                        ? new Color(0.86f, 0.88f, 0.90f, 1f)
                        : new Color(0.06f, 0.06f, 0.10f, 1f);
                }
                UpdateHintText();
                break;
            case Key.Up:
                AdjustPreviewScale(0.25f);
                break;
            case Key.Down:
                AdjustPreviewScale(-0.25f);
                break;
        }
    }

    private void AdjustPreviewScale(float delta)
    {
        PreviewScale = Mathf.Clamp(PreviewScale + delta, 0.5f, 2.0f);
        if (_playerRoot != null && _hostVisual != null && GodotObject.IsInstanceValid(_hostVisual))
        {
            _hostVisual.QueueFree();
            _hostVisual = BuildVisualNode(HostSpec, PreviewScale);
            if (_hostVisual != null)
            {
                _playerRoot.AddChild(_hostVisual);
            }
        }

        UpdateHintText();
        StartPlay();
    }

    private void StartPlay()
    {
        if (_playerRoot == null || _hostVisual == null) return;

        int gen = ++_playGeneration;
        if (_current != null && GodotObject.IsInstanceValid(_current))
        {
            _current.ForceFinishAndRestore();
            _current = null;
        }

        Node2D? hostClone = BuildVisualNode(HostSpec, PreviewScale);
        List<Node2D> disguises = BuildAllDisguises(PreviewScale);
        if (disguises.Count == 0) return;

        float scaledHeight = TargetHeight * PreviewScale;
        var vfx = NNamelessYoukaiMorphVfx.CreateForPreview(
            hostVisual: _hostVisual,
            hostClone: hostClone,
            disguiseVisuals: disguises,
            centerOffset: new Vector2(0f, -scaledHeight * 0.5f),
            visualSize: new Vector2(220f * PreviewScale, scaledHeight),
            scaleFactor: PreviewScale);
        vfx.Paused = _paused;
        _current = vfx;
        _playerRoot.AddChild(vfx);
        _playerRoot.MoveChild(vfx, 0);

        TaskHelper.RunSafely(HoldReleaseAndLoopAsync(vfx, gen));
    }

    private async Task HoldReleaseAndLoopAsync(NNamelessYoukaiMorphVfx vfx, int generation)
    {
        // 模拟玩家在手牌选择界面停留 HoldSeconds 后确认选牌
        float hold = HoldSeconds;
        while (hold > 0f && !vfx.Finished.IsCompleted)
        {
            if (generation != _playGeneration || !IsInsideTree()) return;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            if (!_paused)
            {
                hold -= (float)GetProcessDeltaTime();
            }
        }

        if (generation == _playGeneration && GodotObject.IsInstanceValid(vfx))
        {
            vfx.Release();
        }

        await vfx.Finished;
        if (generation != _playGeneration || !IsInsideTree()) return;

        if (_current == vfx)
        {
            _current = null;
        }

        float wait = LoopDelaySeconds;
        while (wait > 0f)
        {
            if (generation != _playGeneration || !IsInsideTree()) return;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            if (!_paused)
            {
                wait -= (float)GetProcessDeltaTime();
            }
        }

        if (generation == _playGeneration && IsInsideTree())
        {
            StartPlay();
        }
    }

    private static List<Node2D> BuildAllDisguises(float previewScale)
    {
        var result = new List<Node2D>(DisguiseSpecs.Length);
        foreach (PreviewVisualSpec spec in DisguiseSpecs)
        {
            Node2D? visual = BuildVisualNode(spec, previewScale);
            if (visual != null)
            {
                result.Add(visual);
            }
        }

        return result;
    }

    private static Node2D? BuildVisualNode(PreviewVisualSpec spec, float previewScale)
    {
        Texture2D? tex = ResourceLoader.Load<Texture2D>(spec.Path);
        if (tex == null) return null;

        float height = TargetHeight * previewScale;
        if (spec.FrameCount > 1 && spec.FrameWidth > 0 && spec.FrameHeight > 0)
        {
            var frames = new SpriteFrames();
            frames.SetAnimationSpeed("default", spec.Fps);
            frames.SetAnimationLoop("default", true);
            for (int i = 0; i < spec.FrameCount; i++)
            {
                frames.AddFrame("default", new AtlasTexture
                {
                    Atlas = tex,
                    Region = new Rect2(i * spec.FrameWidth, 0, spec.FrameWidth, spec.FrameHeight),
                });
            }

            float scale = height / spec.FrameHeight;
            var anim = new AnimatedSprite2D
            {
                SpriteFrames = frames,
                Animation = "default",
                TextureFilter = TextureFilterEnum.Nearest,
                Scale = Vector2.One * scale,
                // 脚底对齐到 (0, 0)，与战斗内 NCreatureVisuals 坐标系一致
                Position = new Vector2(0f, -height * 0.5f),
            };
            anim.Play("default");
            return anim;
        }

        Vector2 size = tex.GetSize();
        float singleScale = size.Y > 1f ? height / size.Y : previewScale;
        return new Sprite2D
        {
            Texture = tex,
            Scale = Vector2.One * singleScale,
            Position = new Vector2(0f, -height * 0.5f),
        };
    }

    private void UpdateHintText()
    {
        if (_hint == null) return;

        string status = $"\n当前缩放：{PreviewScale:0.00}x" + (_paused ? "　[已暂停]" : string.Empty);
        _hint.Text = HintBaseText + status;
        _hint.AddThemeColorOverride("font_color", _lightBg ? new Color(0.12f, 0.12f, 0.16f) : Colors.White);
    }
}
