using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Helpers;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 未名妖魔变身与 UFO 发光特效预览：在 Godot 编辑器里 F6 运行即可循环查看效果。
/// </summary>
public partial class NNamelessYoukaiPreview : Node2D
{
    private const float TargetHeight = 270f;
    private const string HintBaseText =
        "未名妖魔 变身与 UFO 发光预览（模拟选牌持续变身与发光 → 复原本体时同步按黑雾尾段淡出）\n" +
        "空格 / R 重播　G 重闪边缘花屏　E 模拟选牌结束　1 红 / 2 蓝 / 3 绿　C 切换飞碟　U 开关飞碟　P 暂停　B 切背景　↑ / ↓ 缩放";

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
    [Export] public bool ShowUfoPet { get; set; } = true;

    private ColorRect? _background;
    private Label? _hint;
    private Node2D? _stage;
    private Node2D? _playerRoot;
    private Node2D? _hostVisual;
    private UfoPetVisualsPreview? _ufoVisuals;
    private NNamelessYoukaiMorphVfxPreview? _current;
    private NNamelessYoukaiEdgeGlitchVfx? _edgeGlitch;

    private int _skinIndex;
    private bool _paused;
    private bool _lightBg;
    private int _playGeneration;

    private string CurrentSkin => UfoPetVisuals.SkinOptions[_skinIndex];

    public override void _Ready()
    {
        _background = GetNode<ColorRect>("Background");
        _hint = GetNode<Label>("Hint");
        _stage = GetNode<Node2D>("Stage");
        _playerRoot = GetNode<Node2D>("Stage/PlayerRoot");
        _hostVisual = BuildVisualNode(HostSpec, PreviewScale);
        if (_hostVisual != null)
        {
            _playerRoot.AddChild(_hostVisual);
        }

        if (UfoPetVisualsPreview.CreateFromScene() is { } ufo)
        {
            _ufoVisuals = ufo;
            // 与 PlayerRoot 同属 Stage 子节点，环绕前后遮挡不会越过背景层
            _stage.AddChild(ufo);
            ufo.SetSkin(CurrentSkin);
            ufo.Visible = ShowUfoPet;
            UpdateUfoOrbit();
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
                ApplyPausedState();
                UpdateHintText();
                StartPlay();
                break;
            case Key.E:
                _current?.Release();
                break;
            case Key.G:
                TriggerEdgeGlitch();
                break;
            case Key.Key1:
                SelectSkin(0);
                break;
            case Key.Key2:
                SelectSkin(1);
                break;
            case Key.Key3:
                SelectSkin(2);
                break;
            case Key.C:
                SelectSkin((_skinIndex + 1) % UfoPetVisuals.SkinOptions.Length);
                break;
            case Key.U:
                ShowUfoPet = !ShowUfoPet;
                if (_ufoVisuals != null && GodotObject.IsInstanceValid(_ufoVisuals))
                {
                    _ufoVisuals.Visible = ShowUfoPet;
                    if (!ShowUfoPet) _ufoVisuals.StopGlowImmediate();
                }
                UpdateHintText();
                StartPlay();
                break;
            case Key.P:
                _paused = !_paused;
                ApplyPausedState();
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

    private void SelectSkin(int index)
    {
        _skinIndex = Mathf.PosMod(index, UfoPetVisuals.SkinOptions.Length);
        ShowUfoPet = true;
        if (_ufoVisuals != null && GodotObject.IsInstanceValid(_ufoVisuals))
        {
            _ufoVisuals.Visible = true;
            _ufoVisuals.SetSkin(CurrentSkin);
        }
        _paused = false;
        ApplyPausedState();
        UpdateHintText();
        StartPlay();
    }

    private void ApplyPausedState()
    {
        if (_current != null && GodotObject.IsInstanceValid(_current))
        {
            _current.Paused = _paused;
        }
        if (_ufoVisuals != null && GodotObject.IsInstanceValid(_ufoVisuals))
        {
            _ufoVisuals.Paused = _paused;
        }
        if (_edgeGlitch != null && GodotObject.IsInstanceValid(_edgeGlitch))
        {
            _edgeGlitch.Paused = _paused;
        }
    }

    private void UpdateUfoOrbit()
    {
        if (_playerRoot == null || _ufoVisuals == null || !GodotObject.IsInstanceValid(_ufoVisuals))
        {
            return;
        }

        float scaledHeight = TargetHeight * PreviewScale;
        _ufoVisuals.ConfigurePreviewOrbit(
            _playerRoot,
            new Vector2(0f, -scaledHeight * 0.5f),
            radiusX: Mathf.Max(115f, 130f * PreviewScale));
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

        UpdateUfoOrbit();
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
        var vfx = NNamelessYoukaiMorphVfxPreview.Create(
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
        TriggerEdgeGlitch();

        if (_ufoVisuals != null && GodotObject.IsInstanceValid(_ufoVisuals))
        {
            _ufoVisuals.StopGlowImmediate();
            if (ShowUfoPet)
            {
                _ufoVisuals.SetSkin(CurrentSkin);
                _ufoVisuals.StartGlow();
                UfoPetVisualsPreview ufo = _ufoVisuals;
                vfx.HostVisualRestored += fadeSeconds =>
                {
                    if (gen == _playGeneration && GodotObject.IsInstanceValid(ufo))
                    {
                        ufo.StartFadeOut(fadeSeconds);
                    }
                };
            }
        }

        TaskHelper.RunSafely(HoldReleaseAndLoopAsync(vfx, gen));
    }

    private void TriggerEdgeGlitch()
    {
        _edgeGlitch = NNamelessYoukaiEdgeGlitchVfx.PlayOn(this);
        if (_edgeGlitch != null)
        {
            _edgeGlitch.Paused = _paused;
        }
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

        string ufoLabel = !ShowUfoPet
            ? "隐藏"
            : CurrentSkin switch
            {
                "blue" => "蓝（blue）",
                "green" => "绿（green）",
                _ => "红（red）",
            };
        string status = $"\n当前缩放：{PreviewScale:0.00}x　UFO：{ufoLabel}" + (_paused ? "　[已暂停]" : string.Empty);
        _hint.Text = HintBaseText + status;
        _hint.AddThemeColorOverride("font_color", _lightBg ? new Color(0.12f, 0.12f, 0.16f) : Colors.White);
    }
}
