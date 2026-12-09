using System;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 灵梦「梦想封印」光球轰炸的预览派生类：承接暂停控制与战斗外落点爆炸回调。
/// </summary>
public partial class NReimuOrbBarrageVfxPreview : NReimuOrbBarrageVfx
{
    /// <summary>每颗光球落点爆炸的回调（全局坐标），供战斗外预览播放爆炸。</summary>
    public Action<Vector2>? OrbImpacted { get; set; }

    /// <summary>暂停推进；暂停期间只等帧不前进。</summary>
    public bool Paused { get; set; }

    protected override bool IsPlaybackPaused => Paused;

    /// <summary>从光球场景构造预览派生实例。</summary>
    public static new NReimuOrbBarrageVfxPreview? Create(
        Vector2 source,
        Vector2 target,
        float spreadX = 0f,
        float spreadY = 0f,
        float curveAmplitude = 0f,
        float staggerSeconds = 0f,
        float orbitSeconds = GrowSeconds + SpinSeconds)
    {
        if (TestMode.IsOn)
        {
            return null;
        }

        PackedScene scene = PreloadManager.Cache.GetScene(ScenePath);
        if (scene.Instantiate(PackedScene.GenEditState.Disabled) is not Node2D template)
        {
            return null;
        }

        var vfx = new NReimuOrbBarrageVfxPreview { Name = template.Name };
        foreach (Node child in template.GetChildren())
        {
            template.RemoveChild(child);
            vfx.AddChild(child);
        }

        template.Free();
        vfx.Initialize(source, target, spreadX, spreadY, curveAmplitude, staggerSeconds, orbitSeconds);
        return vfx;
    }

    protected override void OnOrbExploded(Vector2 globalPosition)
    {
        OrbImpacted?.Invoke(globalPosition);
    }
}
