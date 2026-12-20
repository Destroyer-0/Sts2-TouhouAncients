using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 「阴谋」侵蚀卡图高对比数字化材质提供者；挂在 overlay 根节点时仅负责
/// <c>ConspiracyCardPreview.tscn</c> 预览卡的 <c>Face/Portrait</c> 挂接，
/// 实战 <c>NCard</c> 由 <see cref="Patches.AfflictionConspiracyPortraitPatch"/> 统一驱动。
/// </summary>
public partial class NConspiracyOverlay : Control
{
    public const string PortraitShaderPath = "res://shaders/afflictions/conspiracy_portrait.gdshader";
    public static readonly StringName ParamUvRegion = new("uv_region");

    private static ShaderMaterial? _sharedPortraitMat;
    private static bool _warnedMissingShader;

    private TextureRect? _previewPortrait;

    /// <summary>获取全局共享的卡图数字化材质；着色器缺失时记录一次警告并返回 null。</summary>
    public static ShaderMaterial? GetSharedPortraitMaterial()
    {
        if (_sharedPortraitMat != null && GodotObject.IsInstanceValid(_sharedPortraitMat))
        {
            return _sharedPortraitMat;
        }

        Shader? shader = ResourceLoader.Load<Shader>(PortraitShaderPath);
        if (shader == null)
        {
            if (!_warnedMissingShader)
            {
                _warnedMissingShader = true;
                Log.Warn($"[TouhouAncients] 阴谋卡图数字化着色器加载失败：{PortraitShaderPath}");
            }
            return null;
        }

        _sharedPortraitMat = new ShaderMaterial { Shader = shader };
        return _sharedPortraitMat;
    }

    public override void _Ready()
    {
        TextureRect? previewPortrait = GetParent()?.GetNodeOrNull<TextureRect>("Face/Portrait");
        if (previewPortrait == null || !GodotObject.IsInstanceValid(previewPortrait)) return;

        ShaderMaterial? mat = GetSharedPortraitMaterial();
        if (mat == null) return;

        if (previewPortrait.Material != null && previewPortrait.Material != mat) return;

        previewPortrait.Material = mat;
        previewPortrait.SetInstanceShaderParameter(ParamUvRegion, ImageHelper.GetAtlasUvRegion(previewPortrait.Texture));
        _previewPortrait = previewPortrait;
    }

    public override void _ExitTree()
    {
        if (_previewPortrait != null
            && GodotObject.IsInstanceValid(_previewPortrait)
            && _previewPortrait.Material == _sharedPortraitMat)
        {
            _previewPortrait.Material = null;
        }

        _previewPortrait = null;
    }
}
