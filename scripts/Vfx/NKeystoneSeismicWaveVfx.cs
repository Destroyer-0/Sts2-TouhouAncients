using System.Threading;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 要石拔出时的贴地全地面地震波与震中贴地气浪特效，通过 PreloadManager.Cache 复用场景实例。
/// </summary>
public partial class NKeystoneSeismicWaveVfx : Node2D
{
    public const string ScenePath = "res://images/sprite/tenshi/tenshi_keystone_seismic_wave.tscn";

    private const float WaveDuration = 0.62f;
    private const float GustDuration = 0.42f;
    private const float GustStartX = 65f;
    private const float GustEndX = 360f;
    private const float GustY = -18f;

    private ShaderMaterial? _waveMat;
    private ShaderMaterial? _gustMat;
    private Sprite2D? _gustLeft;
    private Sprite2D? _gustRight;
    private CancellationTokenSource? _cts;

    /// <summary>提前将地震波场景加载进 PreloadManager.Cache，避免首次拔出时编译/加载卡顿。</summary>
    public static void Warmup()
    {
        if (TestMode.IsOn)
            return;

        PreloadManager.Cache.GetScene(ScenePath);
    }

    /// <summary>从缓存场景实例化地震波节点。</summary>
    public static NKeystoneSeismicWaveVfx? Create(Vector2 globalPosition)
    {
        if (TestMode.IsOn)
            return null;

        NKeystoneSeismicWaveVfx vfx = PreloadManager.Cache.GetScene(ScenePath)
            .Instantiate<NKeystoneSeismicWaveVfx>(PackedScene.GenEditState.Disabled);
        vfx.GlobalPosition = globalPosition;
        return vfx;
    }

    public override void _Ready()
    {
        ColorRect? waveRect = GetNodeOrNull<ColorRect>("BackBufferCopy/SeismicWaveRect");
        _waveMat = waveRect?.Material as ShaderMaterial;
        _gustLeft = GetNodeOrNull<Sprite2D>("FloorGustLeft");
        _gustRight = GetNodeOrNull<Sprite2D>("FloorGustRight");
        _gustMat = _gustLeft?.Material as ShaderMaterial;

        _waveMat?.SetShaderParameter("progress", 0f);
        _gustMat?.SetShaderParameter("erosion", 0.05f);
        UpdateGustTransform(0f);

        TaskHelper.RunSafely(PlayAsync());
    }

    public override void _ExitTree()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }

    private async Task PlayAsync()
    {
        _cts = new CancellationTokenSource();
        double elapsed = 0.0;

        while (elapsed < WaveDuration && !_cts.IsCancellationRequested && IsInsideTree())
        {
            float waveT = Mathf.Clamp((float)(elapsed / WaveDuration), 0f, 1f);
            _waveMat?.SetShaderParameter("progress", waveT);

            if (elapsed <= GustDuration)
            {
                float gustT = Mathf.Clamp((float)(elapsed / GustDuration), 0f, 1f);
                UpdateGustTransform(gustT);
            }
            else
            {
                HideGusts();
            }

            elapsed += await this.AwaitProcessFrame(_cts.Token);
        }

        if (GodotObject.IsInstanceValid(this))
        {
            this.QueueFreeSafely();
        }
    }

    private void UpdateGustTransform(float t)
    {
        // 前快后缓向左右两侧贴地冲出并拉长，同时抬高溶解阈值消散
        float easeOut = 1f - Mathf.Pow(1f - t, 2.2f);
        float x = Mathf.Lerp(GustStartX, GustEndX, easeOut);
        float scaleX = Mathf.Lerp(0.55f, 2.35f, easeOut);
        float scaleY = Mathf.Lerp(1.05f, 0.78f, easeOut);
        float alpha = 1f - Mathf.SmoothStep(0.45f, 1f, t);

        if (_gustLeft != null && GodotObject.IsInstanceValid(_gustLeft))
        {
            _gustLeft.Position = new Vector2(-x, GustY);
            _gustLeft.Scale = new Vector2(scaleX, scaleY);
            _gustLeft.Modulate = new Color(1f, 1f, 1f, alpha);
        }

        if (_gustRight != null && GodotObject.IsInstanceValid(_gustRight))
        {
            _gustRight.Position = new Vector2(x, GustY);
            _gustRight.Scale = new Vector2(scaleX, scaleY);
            _gustRight.Modulate = new Color(1f, 1f, 1f, alpha);
        }

        _gustMat?.SetShaderParameter("erosion", Mathf.Lerp(0.05f, 0.98f, easeOut));
    }

    private void HideGusts()
    {
        if (_gustLeft is { Visible: true })
            _gustLeft.Visible = false;
        if (_gustRight is { Visible: true })
            _gustRight.Visible = false;
    }
}
