using Godot;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 单次播放序列帧 VFX：入树后自动播放默认动画，播完即销毁。
/// </summary>
public partial class OneShotAnimatedVfx : AnimatedSprite2D
{
    public override void _Ready()
    {
        AnimationFinished += QueueFree;
        if (!IsPlaying())
        {
            Play();
        }
    }
}
