using Godot;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>F6 离线预览，右侧用手动移除或循环计时模拟化劲结束。</summary>
public partial class NServantPreview : Control
{
    private Node2D _stage = null!;
    private Node2D _left = null!;
    private Node2D _right = null!;
    private Label _status = null!;
    private PackedScene _stonesScene = null!;
    private PackedScene _qiScene = null!;
    private NPhilosopherStonesVfx? _stones;
    private NRainbowQiVfx? _qi;
    private bool _loop = true;
    private float _time = -0.4f;
    private double _originalSpeed;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
        _originalSpeed = Engine.TimeScale;
        _stage = GetNode<Node2D>("Stage");
        _stage.ProcessMode = ProcessModeEnum.Pausable;
        _left = _stage.GetNode<Node2D>("Left");
        _right = _stage.GetNode<Node2D>("Right");
        _status = _stage.GetNode<Label>("Status");
        _stonesScene = GD.Load<PackedScene>(NPhilosopherStonesVfx.ScenePath);
        _qiScene = GD.Load<PackedScene>(NRainbowQiVfx.ScenePath);
        Resized += Fit;
        Fit();
        Refresh();
    }

    private void Fit()
    {
        _stage.Scale = Vector2.One * Mathf.Min(Size.X / 1920f, Size.Y / 1080f);
        _stage.Position = Size * 0.5f - new Vector2(960, 540) * _stage.Scale;
    }

    public override void _Process(double delta)
    {
        if (GetTree().Paused || !_loop) return;
        float previous = _time;
        _time += (float)delta;
        if (previous < 0f && _time >= 0f)
        {
            PlayStones();
            PlayQi();
        }
        if (previous < 1.75f && _time >= 1.75f) PlayStones();
        if (previous < 3.3f && _time >= 3.3f) RemoveQi();
        if (_time >= 3.9f) _time = -0.1f;
        if (previous < 0f && _time >= 0f || previous < 3.3f && _time >= 3.3f) Refresh();
    }

    private void PlayStones()
    {
        if (GodotObject.IsInstanceValid(_stones)) _stones!.QueueFree();
        _stones = _stonesScene.Instantiate<NPhilosopherStonesVfx>();
        _left.AddChild(_stones);
    }

    private void PlayQi()
    {
        if (_right.GetNodeOrNull<NRainbowQiVfx>("RainbowQi") is { } active && !active.IsQueuedForDeletion())
        {
            _qi = active;
            _qi.Recast();
            return;
        }
        _qi = _qiScene.Instantiate<NRainbowQiVfx>();
        _qi.Position = new Vector2(0, -130);
        _right.AddChild(_qi);
    }

    private void RemoveQi()
    {
        _qi?.Dismiss();
        _qi = null;
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (input is not InputEventKey { Pressed: true, Echo: false } key) return;
        switch (key.Keycode)
        {
            case Key.Space: GetTree().Paused = !GetTree().Paused; break;
            case Key.S: Engine.TimeScale = Engine.TimeScale < 1 ? 1 : 0.25; break;
            case Key.Key1: _loop = false; PlayStones(); break;
            case Key.Key2: _loop = false; PlayQi(); break;
            case Key.X: _loop = false; RemoveQi(); break;
            case Key.R:
                GetTree().Paused = false;
                _loop = true;
                _time = -0.05f;
                RemoveQi();
                break;
        }
        Refresh();
    }

    private void Refresh()
    {
        string mode = GetTree().Paused ? "暂停" : _loop ? "自动循环" : "手动";
        _status.Text = $"{mode}    {Engine.TimeScale:0.##}×      ·      化劲  {(_qi == null ? "未生效" : "生效中")}";
    }

    public override void _ExitTree()
    {
        Engine.TimeScale = _originalSpeed;
        GetTree().Paused = false;
    }
}
