using Godot;

namespace TouhouAncients.Scripts.Background;

/// <summary>
/// 驱动饕餮尤魔战斗背景中指定图层（Visual2 / Visual4 / Visual6）缓慢上下呼吸位移。
/// </summary>
public partial class YuumaBackgroundAnimator : Node
{
    private const float DefaultV2Amplitude = 1.5f;
    private const float DefaultV2Period = 5.0f;
    private const float DefaultV2Phase = 0.0f;

    private const float DefaultV4Amplitude = 2.5f;
    private const float DefaultV4Period = 3.2f;
    private const float DefaultV4Phase = 0.33f;

    private const float DefaultV6Amplitude = 3.0f;
    private const float DefaultV6Period = 4.5f;
    private const float DefaultV6Phase = 0.66f;

    [Export] public bool Enabled { get; set; } = true;
    [Export] public bool PixelSnap { get; set; } = false;
    [Export(PropertyHint.Range, "0.0,3.0,0.05")] public float TimeScale { get; set; } = 1.0f;

    [ExportGroup("Visual2 (天空底层)")]
    [Export] public NodePath Visual2Path { get; set; } = "../Visual2";
    [Export(PropertyHint.Range, "0.0,20.0,0.1")] public float Visual2Amplitude { get; set; } = DefaultV2Amplitude;
    [Export(PropertyHint.Range, "0.5,20.0,0.1")] public float Visual2Period { get; set; } = DefaultV2Period;
    [Export(PropertyHint.Range, "0.0,1.0,0.01")] public float Visual2Phase { get; set; } = DefaultV2Phase;

    [ExportGroup("Visual4 (火焰)")]
    [Export] public NodePath Visual4Path { get; set; } = "../Visual4";
    [Export(PropertyHint.Range, "0.0,20.0,0.1")] public float Visual4Amplitude { get; set; } = DefaultV4Amplitude;
    [Export(PropertyHint.Range, "0.5,20.0,0.1")] public float Visual4Period { get; set; } = DefaultV4Period;
    [Export(PropertyHint.Range, "0.0,1.0,0.01")] public float Visual4Phase { get; set; } = DefaultV4Phase;

    [ExportGroup("Visual6 (顶云)")]
    [Export] public NodePath Visual6Path { get; set; } = "../Visual6";
    [Export(PropertyHint.Range, "0.0,20.0,0.1")] public float Visual6Amplitude { get; set; } = DefaultV6Amplitude;
    [Export(PropertyHint.Range, "0.5,20.0,0.1")] public float Visual6Period { get; set; } = DefaultV6Period;
    [Export(PropertyHint.Range, "0.0,1.0,0.01")] public float Visual6Phase { get; set; } = DefaultV6Phase;

    private struct LayerState
    {
        public Control? Node;
        public float BaseTop;
        public float BaseBottom;
    }

    private LayerState _v2;
    private LayerState _v4;
    private LayerState _v6;
    private double _elapsed;

    public override void _Ready()
    {
        _v2 = BindLayer(Visual2Path, "Visual2");
        _v4 = BindLayer(Visual4Path, "Visual4");
        _v6 = BindLayer(Visual6Path, "Visual6");
    }

    public override void _Process(double delta)
    {
        if (!Enabled)
        {
            return;
        }

        _elapsed += delta * TimeScale;
        ApplyBreath(_v2, Visual2Amplitude, Visual2Period, Visual2Phase);
        ApplyBreath(_v4, Visual4Amplitude, Visual4Period, Visual4Phase);
        ApplyBreath(_v6, Visual6Amplitude, Visual6Period, Visual6Phase);
    }

    public void ResetTime()
    {
        _elapsed = 0.0;
        ApplyBreath(_v2, Visual2Amplitude, Visual2Period, Visual2Phase);
        ApplyBreath(_v4, Visual4Amplitude, Visual4Period, Visual4Phase);
        ApplyBreath(_v6, Visual6Amplitude, Visual6Period, Visual6Phase);
    }

    public void ResetDefaults()
    {
        TimeScale = 1.0f;
        PixelSnap = false;
        Visual2Amplitude = DefaultV2Amplitude;
        Visual2Period = DefaultV2Period;
        Visual2Phase = DefaultV2Phase;
        Visual4Amplitude = DefaultV4Amplitude;
        Visual4Period = DefaultV4Period;
        Visual4Phase = DefaultV4Phase;
        Visual6Amplitude = DefaultV6Amplitude;
        Visual6Period = DefaultV6Period;
        Visual6Phase = DefaultV6Phase;
        ResetTime();
    }

    private LayerState BindLayer(NodePath path, string fallbackName)
    {
        Control? node = null;
        if (!path.IsEmpty)
        {
            node = GetNodeOrNull<Control>(path);
        }

        // 兼容后续将 Visual 移入父容器（如 Layers）缩放的场景结构
        node ??= GetParent()?.FindChild(fallbackName, true, false) as Control;
        if (node == null)
        {
            return default;
        }

        return new LayerState
        {
            Node = node,
            BaseTop = node.OffsetTop,
            BaseBottom = node.OffsetBottom,
        };
    }

    private void ApplyBreath(LayerState state, float amplitude, float period, float phase)
    {
        if (state.Node == null)
        {
            return;
        }

        float offsetY = 0f;
        if (amplitude > 0f && period > 0.001f)
        {
            double angle = (_elapsed / period + phase) * Mathf.Tau;
            offsetY = (float)(Mathf.Sin(angle) * amplitude);
            if (PixelSnap)
            {
                offsetY = Mathf.Round(offsetY);
            }
        }

        state.Node.OffsetTop = state.BaseTop + offsetY;
        state.Node.OffsetBottom = state.BaseBottom + offsetY;
    }
}
