using System.Threading.Tasks;
using Godot;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>冈格尼尔纯特效离线预览：F6 运行 scenes/debug/GungnirPreview.tscn 可循环观看（空格 / R 重播）。</summary>
public partial class NGungnirPreview : Node2D
{
    private Camera2D? _camera;
    private Node2D? _playerHolder;
    private Node2D? _enemyHolder;
    private Node2D? _vfxLayer;
    private Label? _statusLabel;

    private float _shakeRemaining;
    private string _currentStatus = "准备中…";
    private const float ShakeDuration = 0.22f;
    private const float ShakeMaxOffset = 14f;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;

        _camera = GetNodeOrNull<Camera2D>("Camera");
        _playerHolder = GetNodeOrNull<Node2D>("PlayerHolder");
        _enemyHolder = GetNodeOrNull<Node2D>("EnemyHolder");
        _vfxLayer = GetNodeOrNull<Node2D>("VfxLayer");
        _statusLabel = GetNodeOrNull<Label>("StatusLabel");

        if (_playerHolder != null) _playerHolder.ProcessMode = ProcessModeEnum.Pausable;
        if (_enemyHolder != null) _enemyHolder.ProcessMode = ProcessModeEnum.Pausable;
        if (_vfxLayer != null) _vfxLayer.ProcessMode = ProcessModeEnum.Pausable;

        QueueRedraw();
        _ = RunShowcaseAsync();
    }

    public override void _ExitTree()
    {
        if (GetTree() is { Paused: true } tree)
        {
            tree.Paused = false;
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
            return;

        if (key.Keycode == Key.Space)
        {
            GetTree().Paused = !GetTree().Paused;
            RefreshStatusLabel();
        }
        else if (key.Keycode == Key.R)
        {
            GetTree().Paused = false;
            GetTree().ReloadCurrentScene();
        }
    }

    public override void _Process(double delta)
    {
        if (GetTree().Paused)
            return;

        if (_camera == null || !GodotObject.IsInstanceValid(_camera))
            return;

        if (_shakeRemaining > 0f)
        {
            _shakeRemaining = Mathf.Max(0f, _shakeRemaining - (float)delta);
            float strength = (_shakeRemaining / ShakeDuration) * ShakeMaxOffset;
            _camera.Offset = new Vector2(
                (float)GD.RandRange(-strength, strength),
                (float)GD.RandRange(-strength, strength));
        }
        else if (_camera.Offset != Vector2.Zero)
        {
            _camera.Offset = Vector2.Zero;
        }
    }

    public override void _Draw()
    {
        // 带网格与同心圆的暗色背景，方便观察局部玻璃折射与扭曲
        DrawRect(new Rect2(0, 0, 1920, 1080), new Color(0.06f, 0.05f, 0.08f, 1f));
        DrawRect(new Rect2(0, 740, 1920, 340), new Color(0.10f, 0.07f, 0.11f, 1f));

        Color gridCol = new(0.24f, 0.18f, 0.28f, 0.55f);
        Color majorCol = new(0.38f, 0.24f, 0.36f, 0.65f);
        for (int x = 0; x <= 1920; x += 64)
        {
            DrawLine(new Vector2(x, 0), new Vector2(x, 1080), x % 256 == 0 ? majorCol : gridCol, x % 256 == 0 ? 2f : 1f);
        }
        for (int y = 0; y <= 1080; y += 64)
        {
            DrawLine(new Vector2(0, y), new Vector2(1920, y), y % 256 == 0 ? majorCol : gridCol, y % 256 == 0 ? 2f : 1f);
        }

        Vector2 enemyPos = _enemyHolder?.Position ?? new Vector2(1380, 610);
        for (int r = 90; r <= 330; r += 60)
        {
            DrawArc(enemyPos, r, 0f, Mathf.Tau, 64, new Color(0.55f, 0.30f, 0.42f, 0.42f), 2f);
        }
        DrawLine(new Vector2(0, 740), new Vector2(1920, 740), new Color(0.58f, 0.28f, 0.38f, 0.7f), 2f);
    }

    private async Task RunShowcaseAsync()
    {
        if (_playerHolder == null || _enemyHolder == null || _vfxLayer == null)
            return;

        NGungnirSpearVfx? spear1 = NGungnirSpearVfx.CreateForPreview(_vfxLayer, 0.0);
        NGungnirSpearVfx? spear2 = NGungnirSpearVfx.CreateForPreview(_vfxLayer, 0.5);
        if (spear1 == null || spear2 == null)
            return;

        _playerHolder.AddChild(spear1);
        _playerHolder.AddChild(spear2);

        SetStatus("阶段：Ba000~033 凝聚生成 + 双枪共享轨道前后环绕");
        await WaitAsync(1.85f);
        if (!IsInsideTree()) return;

        Vector2 enemyPos = _enemyHolder.GlobalPosition;

        SetStatus("阶段：掷出（Bb000~014 尾迹）→ 命中玻璃碎裂/扭曲/震屏 → 粒子分解重凝聚");
        await spear1.ThrowAndWaitImpactAsync(enemyPos);
        if (!IsInsideTree()) return;
        OnImpact(enemyPos);

        await WaitAsync(2.30f);
        if (!IsInsideTree()) return;

        SetStatus("阶段：第二杆投掷 → 命中玻璃碎裂/扭曲/震屏 → 轨道原位重凝聚");
        await spear2.ThrowAndWaitImpactAsync(enemyPos);
        if (!IsInsideTree()) return;
        OnImpact(enemyPos);

        await WaitAsync(2.40f);
        if (!IsInsideTree()) return;

        GetTree().ReloadCurrentScene();
    }

    private void OnImpact(Vector2 enemyPos)
    {
        _shakeRemaining = ShakeDuration;

        if (_vfxLayer != null && NGungnirImpactShatterVfx.CreateAt(enemyPos) is { } shatter)
        {
            _vfxLayer.AddChild(shatter);
        }

        SpawnBloodyPlaceholder(enemyPos);
    }

    private void SpawnBloodyPlaceholder(Vector2 globalPos)
    {
        if (_vfxLayer == null)
            return;

        // 离线预览无原版 vfx_bloody_impact，用短红闪圆盘标示其触发时刻
        Polygon2D flash = new()
        {
            Polygon = BuildCirclePolygon(84f, 24),
            Color = new Color(1f, 0.14f, 0.24f, 0.78f),
            GlobalPosition = globalPos,
            Scale = new Vector2(0.35f, 0.35f),
            ZIndex = 1,
        };
        _vfxLayer.AddChild(flash);

        Tween tween = flash.CreateTween();
        tween.TweenProperty(flash, "scale", new Vector2(1.45f, 1.45f), 0.18f)
            .SetEase(Tween.EaseType.Out)
            .SetTrans(Tween.TransitionType.Cubic);
        tween.Parallel().TweenProperty(flash, "color:a", 0f, 0.22f)
            .SetEase(Tween.EaseType.In);
        tween.Chain().TweenCallback(Callable.From(flash.QueueFree));
    }

    private static Vector2[] BuildCirclePolygon(float radius, int segments)
    {
        Vector2[] pts = new Vector2[segments];
        for (int i = 0; i < segments; i++)
        {
            float a = (float)i / segments * Mathf.Tau;
            pts[i] = new Vector2(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius);
        }
        return pts;
    }

    private void SetStatus(string text)
    {
        _currentStatus = text;
        RefreshStatusLabel();
    }

    private void RefreshStatusLabel()
    {
        if (_statusLabel != null && GodotObject.IsInstanceValid(_statusLabel))
        {
            _statusLabel.Text = GetTree().Paused ? $"[已暂停] {_currentStatus}" : _currentStatus;
        }
    }

    private async Task WaitAsync(float seconds)
    {
        await ToSignal(GetTree().CreateTimer(seconds, processAlways: false), SceneTreeTimer.SignalName.Timeout);
    }
}
