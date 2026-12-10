using System.Linq;
using Godot;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 血海粒子场：统一开关根节点下所有 GpuParticles2D 的发射（脚底沸腾 / 背后血雾共用）。
/// </summary>
public partial class NYuumaBloodParticleField : Node2D
{
    private GpuParticles2D[] _emitters = [];

    public override void _Ready()
    {
        _emitters = GetChildren().OfType<GpuParticles2D>().ToArray();
    }

    public void Start()
    {
        // 子节点可能还没走过 _Ready（延迟入树），这里兜一次采集
        if (_emitters.Length == 0)
            _emitters = GetChildren().OfType<GpuParticles2D>().ToArray();

        foreach (GpuParticles2D emitter in _emitters)
            emitter.Emitting = true;
    }

    public void Stop()
    {
        foreach (GpuParticles2D emitter in _emitters)
            emitter.Emitting = false;
    }
}
