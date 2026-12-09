using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Helpers;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 未名妖魔变身特效的预览派生类：提供暂停定格与离线立绘替身播放入口。
/// </summary>
public partial class NNamelessYoukaiMorphVfxPreview : NNamelessYoukaiMorphVfx
{
    /// <summary>预览暂停开关。</summary>
    public bool Paused { get; set; }

    protected override bool IsPlaybackPaused => Paused;

    /// <summary>供独立预览场景复用同一套持续变身与收尾晕开逻辑。</summary>
    public static NNamelessYoukaiMorphVfxPreview Create(
        Node2D hostVisual,
        Node2D? hostClone,
        IReadOnlyList<Node2D> disguiseVisuals,
        Vector2 centerOffset,
        Vector2 visualSize,
        float scaleFactor = 1f)
    {
        float clampedScale = Mathf.Max(scaleFactor, 0.1f);
        var vfx = new NNamelessYoukaiMorphVfxPreview
        {
            Name = MorphNodeName,
            Position = Vector2.Zero,
        };
        vfx.SetupLayers(hostVisual, centerOffset, visualSize, clampedScale, clampedScale, hostVisual.Modulate);
        vfx.Ready += () => TaskHelper.RunSafely(vfx.RunPreparedSequenceAsync(hostClone, disguiseVisuals));
        return vfx;
    }

    private async Task RunPreparedSequenceAsync(Node2D? hostClone, IReadOnlyList<Node2D> disguises)
    {
        try
        {
            if (hostClone != null)
            {
                hostClone.Visible = false;
                MorphGroup.AddChild(hostClone);
            }

            foreach (Node2D vis in disguises)
            {
                vis.Visible = false;
                MorphGroup.AddChild(vis);
            }

            if (disguises.Count == 0)
            {
                return;
            }

            await PlayTimelineAsync(hostClone, disguises);
        }
        finally
        {
            FinishAndCleanup();
        }
    }
}
