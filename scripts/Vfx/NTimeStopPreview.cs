using Godot;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>F6 离线预览时停，固定停留一秒代替实战中长短不一的飞刀演出。</summary>
public partial class NTimeStopPreview : Control
{
    private const float ReleaseAt = NTimeStopVfx.WaveSeconds + 1f;
    private const float EndAt = ReleaseAt + NTimeStopVfx.RecoverSeconds;

    private ShaderMaterial _filter = null!;
    private Sprite2D _watch = null!;
    private AudioStreamPlayer _stop = null!;
    private AudioStreamPlayer _resume = null!;
    private Label _status = null!;
    private ColorRect _progress = null!;
    private float _time = -0.5f;
    private bool _paused;
    private bool _slow;
    private bool _muted;

    public override void _Ready()
    {
        _filter = (ShaderMaterial)GetNode<ColorRect>("Filter").Material;
        _watch = GetNode<Sprite2D>("Watch");
        _stop = GetNode<AudioStreamPlayer>("StopSound");
        _resume = GetNode<AudioStreamPlayer>("ResumeSound");
        _status = GetNode<Label>("Hud/Status");
        _progress = GetNode<ColorRect>("Hud/Progress");
        Resized += Refresh;
        Refresh();
    }

    public override void _Process(double delta)
    {
        if (_paused) return;

        float previous = _time;
        _time += (float)delta * (_slow ? 0.5f : 1f);
        if (_time >= EndAt + 1.5f)
        {
            Replay();
            return;
        }

        if (previous < 0f && _time >= 0f) _stop.Play();
        if (previous < ReleaseAt && _time >= ReleaseAt) _resume.Play();
        Refresh();
    }

    private void Replay()
    {
        _time = 0f;
        _paused = false;
        _resume.Stop();
        _stop.Stop();
        _resume.StreamPaused = _stop.StreamPaused = false;
        _stop.Play();
        Refresh();
    }

    private void Refresh()
    {
        float time = Mathf.Clamp(_time, 0f, EndAt);
        _filter.SetShaderParameter("aspect", Size.X / Mathf.Max(1f, Size.Y));
        _filter.SetShaderParameter("wave_phase", NTimeStopVfx.WavePhaseAt(time));
        _filter.SetShaderParameter("recover", NTimeStopVfx.RecoveryAt(time - ReleaseAt));
        NTimeStopVfx.UpdateWatch(_watch, Size, _time);

        string phase = _time switch
        {
            < 0f => "准备",
            < NTimeStopVfx.ExpandSeconds => "扩散",
            < NTimeStopVfx.WaveSeconds => "收回",
            < ReleaseAt => "时停",
            < EndAt => "恢复",
            _ => "结束",
        };
        _progress.AnchorRight = time / EndAt;
        _status.Text = $"{phase}  {time:0.00} s    {(_paused ? "暂停" : _slow ? "0.5×" : "1×")}{(_muted ? "   静音" : "")}";
    }

    public override void _UnhandledInput(InputEvent input)
    {
        if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
        {
            _filter.SetShaderParameter("ring_center", click.Position / Size);
            Replay();
            return;
        }

        if (input is not InputEventKey { Pressed: true, Echo: false } key) return;
        switch (key.Keycode)
        {
            case Key.Space:
                _paused = !_paused;
                _stop.StreamPaused = _resume.StreamPaused = _paused;
                break;
            case Key.R:
                Replay();
                return;
            case Key.S:
                _slow = !_slow;
                _stop.PitchScale = _resume.PitchScale = _slow ? 0.5f : 1f;
                break;
            case Key.M:
                _muted = !_muted;
                _stop.VolumeDb = _muted ? -80f : Mathf.LinearToDb(0.8f);
                _resume.VolumeDb = _muted ? -80f : 0f;
                break;
            case Key.B:
                var night = GetNode<TextureRect>("Night");
                night.Visible = !night.Visible;
                break;
            case Key.H:
                var hud = GetNode<Control>("Hud");
                hud.Visible = !hud.Visible;
                break;
        }
        Refresh();
    }
}
