using Godot;

namespace TouhouAncients.Scripts.Vfx;

public partial class NAncientEntrancePreview : Control
{
    // 顺序对应 AncientEntrancePatch 的样式号，猯藏的两张背景各有一段动画。
    private static readonly (string Title, string Image)[] Styles =
    [
        ("博丽灵梦", "HakureiReimu.png"),
        ("比那名居天子", "HinanawiTenshi.png"),
        ("蓬莱山辉夜", "HouraisanKaguya.png"),
        ("因幡帝", "InabaTewi.png"),
        ("纯狐", "Junko.png"),
        ("鬼人正邪", "KijinSeija.png"),
        ("雾雨魔理沙", "KirisameMarisa.png"),
        ("古明地觉", "KomejiSatori.png"),
        ("东风谷早苗", "KotiyaSanae.png"),
        ("梅蒂欣·梅兰可莉", "MedicineMelancholy.png"),
        ("蕾米莉亚·斯卡雷特", "RemiliaScarlet.png"),
        ("西行寺幽幽子", "SaigyoujiYuyuko.png"),
        ("饕餮尤魔", "ToutetsuYuuma.png"),
        ("渡里贝子", "WatariNina.png"),
        ("依神姐妹", "YorigamiSister.png"),
        ("二岩猯藏 ①", "FutatsuiwaMamizou.png"),
        ("二岩猯藏 ②", "FutatsuiwaMamizou2.png"),
        ("蔷薇偶像·古明地恋", "IdleKoishi.jpg"),
        ("哆来咪·苏伊特", "DoremySweet.png"),
        ("稗田阿求", "HiedaNoAkyuu.png")
    ];
    private static readonly float[] Speeds = [.25f, .5f, 1f, 1.5f, 2f];
    private NAncientEntranceTransition? _effect;
    private OptionButton _style = null!;
    private OptionButton _speed = null!;
    private Button _pause = null!;
    private CheckButton _auto = null!;
    private HSlider _timeline = null!;
    private Label _time = null!;
    private float _seconds;
    private float _hold;
    private bool _paused;
    private bool _dragging;

    public override void _Ready()
    {
        var bar = GetNode<Control>("Hud/Layout/Controls");
        _style = bar.GetNode<OptionButton>("Style");
        _speed = bar.GetNode<OptionButton>("Speed");
        _auto = bar.GetNode<CheckButton>("Auto");
        _pause = bar.GetNode<Button>("Pause");
        _time = bar.GetNode<Label>("Time");
        _timeline = GetNode<HSlider>("Hud/Layout/Timeline");
        for (int i = 0; i < Styles.Length; i++)
            _style.AddItem($"{i:D2}   {Styles[i].Title}");
        foreach (float speed in Speeds) _speed.AddItem($"{speed}×");
        _speed.Select(2);
        _style.ItemSelected += index => SelectStyle((int)index);
        bar.GetNode<Button>("Previous").Pressed += () => Step(-1);
        bar.GetNode<Button>("Next").Pressed += () => Step(1);
        bar.GetNode<Button>("Replay").Pressed += Replay;
        _pause.Pressed += TogglePause;
        _timeline.DragStarted += () => _dragging = true;
        _timeline.DragEnded += _ => _dragging = false;
        _timeline.ValueChanged += value => Seek((float)value);
        Resized += () => Seek(_seconds);
        SelectStyle(18);
    }

    private void Step(int direction) => SelectStyle(Mathf.PosMod(_style.Selected + direction, Styles.Length));

    private void SelectStyle(int index)
    {
        _style.Select(index);
        if (_effect != null)
        {
            RemoveChild(_effect);
            _effect.QueueFree();
        }
        GetNode<TextureRect>("Background").Texture = GD.Load<Texture2D>("res://images/" + Styles[index].Image);
        _effect = NAncientEntranceTransition.Create(this, index);
        if (_effect == null)
        {
            _time.Text = "加载失败";
            return;
        }
        _timeline.MaxValue = NAncientEntranceTransition.LeadIn + _effect.Duration;
        _timeline.Editable = index != 18;
        _timeline.TooltipText = index == 18 ? "梦魂粒子实时播放，按 R 重播" : "";
        Replay();
    }

    private void Replay()
    {
        _paused = false;
        Seek(0f);
    }

    private void TogglePause()
    {
        if (_seconds >= _timeline.MaxValue) Replay();
        else
        {
            _paused = !_paused;
            Seek(_seconds);
        }
    }

    private void Seek(float seconds)
    {
        if (_effect == null) return;
        _hold = 0f;
        _seconds = seconds;
        _effect.Visible = seconds < _timeline.MaxValue;
        _effect.Seek(seconds, _paused ? 0f : Speeds[_speed.Selected]);
        _timeline.SetValueNoSignal(seconds);
        _time.Text = $"{_timeline.Value:0.00} / {_timeline.MaxValue:0.00} s";
        _pause.Text = !_effect.Visible ? "播放" : _paused ? "继续" : "暂停";
    }

    public override void _Process(double delta)
    {
        if (_paused || _dragging || _effect == null) return;
        if (_seconds < _timeline.MaxValue)
            Seek(Mathf.Min(_seconds + (float)delta * Speeds[_speed.Selected], (float)_timeline.MaxValue));
        else if (_auto.ButtonPressed)
        {
            _hold += (float)delta;
            if (_hold >= .7f) Step(1);
        }
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;
        switch (key.Keycode)
        {
            case Key.Left: Step(-1); break;
            case Key.Right: Step(1); break;
            case Key.Space: TogglePause(); break;
            case Key.R: Replay(); break;
            case Key.H:
                var hud = GetNode<Control>("Hud");
                hud.Visible = !hud.Visible;
                break;
            default: return;
        }
        GetViewport().SetInputAsHandled();
    }
}
