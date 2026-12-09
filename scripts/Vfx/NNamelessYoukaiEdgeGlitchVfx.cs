using Godot;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 未名妖魔本地全屏边缘花屏特效：在屏幕四周与四角短暂闪过数据损坏风块状伪影，不拦截输入。
/// </summary>
public partial class NNamelessYoukaiEdgeGlitchVfx : ColorRect
{
    private const string NodeName = "NamelessYoukaiEdgeGlitchVfx";
    private const string ShaderPath = "res://shaders/nameless_youkai_edge_glitch.gdshader";
    private const float TotalSeconds = 0.28f;
    private const float StepHz = 18f;

    private static readonly StringName ParamIntensity = new("intensity");
    private static readonly StringName ParamGlitchStep = new("glitch_step");
    private static readonly StringName ParamAspectRatio = new("aspect_ratio");

    private ShaderMaterial? _material;
    private float _elapsed;
    private float _stepOffset;

    /// <summary>预览场景用暂停开关。</summary>
    public bool Paused { get; set; }

    /// <summary>在当前战斗房间的本地视口边缘短暂闪过一次块状花屏。</summary>
    public static NNamelessYoukaiEdgeGlitchVfx? Play()
    {
        if (TestMode.IsOn || SaveManager.Instance.PrefsSave.FastMode == FastModeType.Instant)
        {
            return null;
        }

        NCombatRoom? room = NCombatRoom.Instance;
        if (room == null || !GodotObject.IsInstanceValid(room))
        {
            return null;
        }

        return PlayOn(room);
    }

    /// <summary>挂到指定宿主节点上播放（兼容战斗房间与独立预览场景）。</summary>
    public static NNamelessYoukaiEdgeGlitchVfx? PlayOn(Node host)
    {
        if (!GodotObject.IsInstanceValid(host))
        {
            return null;
        }

        if (host.GetNodeOrNull<NNamelessYoukaiEdgeGlitchVfx>(NodeName) is { } existing)
        {
            existing.GetParent()?.RemoveChild(existing);
            existing.QueueFree();
        }

        Shader? shader = ResourceLoader.Load<Shader>(ShaderPath);
        if (shader == null)
        {
            return null;
        }

        Vector2 screenSize = host.GetViewport()?.GetVisibleRect().Size ?? new Vector2(1920f, 1080f);
        var mat = new ShaderMaterial { Shader = shader };
        mat.SetShaderParameter(ParamIntensity, 0f);
        mat.SetShaderParameter(ParamGlitchStep, 0f);
        mat.SetShaderParameter(ParamAspectRatio, screenSize.X / Mathf.Max(1f, screenSize.Y));

        var vfx = new NNamelessYoukaiEdgeGlitchVfx
        {
            Name = NodeName,
            Material = mat,
            MouseFilter = MouseFilterEnum.Ignore,
            ZIndex = 200,
            _material = mat,
            _stepOffset = (float)GD.RandRange(0.0, 100.0),
        };
        vfx.SetAnchorsPreset(LayoutPreset.TopLeft);
        vfx.Position = Vector2.Zero;
        vfx.Size = screenSize;

        // 显式捕获最新视口缓冲，避免与角色 CanvasGroup 同帧共存时读到旧帧
        vfx.AddChild(new BackBufferCopy
        {
            Name = "EdgeGlitchCapture",
            CopyMode = BackBufferCopy.CopyModeEnum.Viewport,
            ZIndex = -1,
        });

        host.AddChild(vfx);
        vfx.ApplyFrame(0f);
        return vfx;
    }

    public override void _Process(double delta)
    {
        if (Paused) return;

        _elapsed += (float)delta;
        float progress = _elapsed / TotalSeconds;
        if (progress >= 1f)
        {
            QueueFree();
            return;
        }

        ApplyFrame(progress);
    }

    private void ApplyFrame(float progress)
    {
        if (_material == null || !GodotObject.IsInstanceValid(_material)) return;

        // 快进 → 短暂维持峰值 → 迅速退回边缘消失
        float intensity = progress < 0.18f
            ? Mathf.Lerp(0.45f, 1f, progress / 0.18f)
            : (progress < 0.56f ? 1f : 1f - (progress - 0.56f) / 0.44f);

        Vector2 screenSize = GetViewport()?.GetVisibleRect().Size ?? Size;
        if (screenSize.X > 1f && screenSize.Y > 1f)
        {
            Size = screenSize;
            _material.SetShaderParameter(ParamAspectRatio, screenSize.X / screenSize.Y);
        }

        _material.SetShaderParameter(ParamIntensity, Mathf.Clamp(intensity, 0f, 1f));
        _material.SetShaderParameter(ParamGlitchStep, Mathf.Floor(_elapsed * StepHz) + _stepOffset);
    }
}
