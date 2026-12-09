using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Helpers;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// UFO 宠物视觉的预览派生类：承接暂停控制、模拟环绕轨道，以及编辑器未挂载本体 PCK 时的程序化光效回退。
/// </summary>
public partial class UfoPetVisualsPreview : UfoPetVisuals
{
    private const string UfoScenePath = "res://scenes/creature_visuals/UfoPetMonster.tscn";
    // 启用预览光剑回退时取消注释
    // private static readonly float[] VoidSpikeAngles = [-0.5235988f, 0.2617994f, 2.8797934f, -2.6179938f];

    private static Texture2D? _fallbackHaloTex;
    // private static Texture2D? _fallbackSpikeTex;
    private static Texture2D? _fallbackRingTex;
    private static Texture2D? _fallbackFlareTex;

    private Node2D? _previewAnchor;
    private Vector2 _previewCenterOffset;
    private float _previewRadiusX = MinRadiusX;

    private Sprite2D? _fallbackHalo;
    private readonly List<Node2D> _fallbackSpikes = [];

    /// <summary>预览暂停开关。</summary>
    public bool Paused { get; set; }

    protected override bool IsPlaybackPaused => Paused;

    /// <summary>从 UFO 场景构造预览派生实例，复用其中的精灵与标记子节点。</summary>
    public static UfoPetVisualsPreview? CreateFromScene()
    {
        PackedScene scene = PreloadManager.Cache.GetScene(UfoScenePath);
        if (scene.Instantiate(PackedScene.GenEditState.Disabled) is not Node2D template)
        {
            return null;
        }

        var preview = new UfoPetVisualsPreview { Name = template.Name };
        foreach (Node child in template.GetChildren())
        {
            bool unique = child.UniqueNameInOwner;
            template.RemoveChild(child);
            preview.AddChild(child);
            child.Owner = preview;
            child.UniqueNameInOwner = unique;
        }

        template.Free();
        return preview;
    }

    /// <summary>配置预览环绕锚点，复用与战斗内一致的椭圆轨迹与前后遮挡。</summary>
    public void ConfigurePreviewOrbit(Node2D anchor, Vector2 centerOffset, float radiusX = MinRadiusX)
    {
        _previewAnchor = anchor;
        _previewCenterOffset = centerOffset;
        _previewRadiusX = Mathf.Max(MinRadiusX, radiusX);
        UpdateOrbit();
    }

    protected override void UpdateOrbit()
    {
        if (_previewAnchor != null && GodotObject.IsInstanceValid(_previewAnchor))
        {
            Vector2 orbitCenter = _previewAnchor.Position + _previewCenterOffset;
            ApplyOrbitTransform(this, _previewAnchor, orbitCenter, _previewRadiusX, RadiusY);
            return;
        }

        base.UpdateOrbit();
    }

    protected override void EnsureGlowLayers()
    {
        base.EnsureGlowLayers();
        if (HasVoidFormVisuals || GlowRoot == null || !GodotObject.IsInstanceValid(GlowRoot))
        {
            return;
        }

        if (_fallbackHalo != null && GodotObject.IsInstanceValid(_fallbackHalo))
        {
            return;
        }

        var additiveMat = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        _fallbackHalo = new Sprite2D
        {
            Name = "PreviewFallbackHalo",
            Texture = GetFallbackHaloTexture(),
            Material = additiveMat,
            Scale = Vector2.One * 0.86f,
        };
        GlowRoot.AddChild(_fallbackHalo);

        _fallbackSpikes.Clear();
        // 启用预览光剑回退时取消注释
        // Texture2D spikeTex = GetFallbackSpikeTexture();
        // foreach (float angle in VoidSpikeAngles)
        // {
        //     var pivot = new Node2D { Rotation = angle };
        //     var spike = new Sprite2D
        //     {
        //         Texture = spikeTex,
        //         Material = additiveMat,
        //         Position = new Vector2(42f, 0f),
        //         Scale = Vector2.One * 0.30f,
        //     };
        //     pivot.AddChild(spike);
        //     GlowRoot.AddChild(pivot);
        //     _fallbackSpikes.Add(pivot);
        // }
    }

    protected override void UpdateGlowVisuals(float intensity, float pulse, GlowPalette palette)
    {
        if (HasVoidFormVisuals)
        {
            base.UpdateGlowVisuals(intensity, pulse, palette);
            return;
        }

        if (_fallbackHalo != null && GodotObject.IsInstanceValid(_fallbackHalo))
        {
            float haloScale = 0.88f * (0.94f + 0.10f * pulse) * (0.65f + 0.35f * intensity);
            _fallbackHalo.Scale = Vector2.One * haloScale;
            _fallbackHalo.SelfModulate = new Color(palette.Bright.R, palette.Bright.G, palette.Bright.B, 0.85f * intensity * pulse);
        }

        float spikeScale = Mathf.Lerp(0.55f, 1.0f, intensity) * (0.94f + 0.06f * pulse);
        foreach (Node2D pivot in _fallbackSpikes)
        {
            if (!GodotObject.IsInstanceValid(pivot))
            {
                continue;
            }

            pivot.Scale = Vector2.One * spikeScale;
            if (pivot.GetChildOrNull<Sprite2D>(0) is { } spike)
            {
                spike.SelfModulate = new Color(palette.Bright.R, palette.Bright.G, palette.Bright.B, 0.92f * intensity);
            }
        }
    }

    protected override void ApplyGlowColor()
    {
        base.ApplyGlowColor();
        if (HasVoidFormVisuals)
        {
            return;
        }

        GlowPalette palette = ResolveGlowPalette(Skin);
        if (_fallbackHalo != null && GodotObject.IsInstanceValid(_fallbackHalo))
        {
            _fallbackHalo.SelfModulate = new Color(palette.Bright.R, palette.Bright.G, palette.Bright.B, _fallbackHalo.SelfModulate.A);
        }

        foreach (Node2D pivot in _fallbackSpikes)
        {
            if (GodotObject.IsInstanceValid(pivot) && pivot.GetChildOrNull<Sprite2D>(0) is { } spike)
            {
                spike.SelfModulate = new Color(palette.Bright.R, palette.Bright.G, palette.Bright.B, spike.SelfModulate.A);
            }
        }
    }

    protected override bool SpawnCastBurst(GlowPalette palette)
    {
        if (base.SpawnCastBurst(palette))
        {
            return true;
        }

        if (BurstRoot == null || !GodotObject.IsInstanceValid(BurstRoot))
        {
            return false;
        }

        var additiveMat = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };

        var flash = new Sprite2D
        {
            Texture = GetFallbackHaloTexture(),
            Material = additiveMat,
            Scale = Vector2.One * 0.25f,
            SelfModulate = new Color(palette.Bright.R, palette.Bright.G, palette.Bright.B, 0.9f),
        };
        BurstRoot.AddChild(flash);
        TaskHelper.RunSafely(AnimateFallbackSpriteAsync(flash, 0.25f, 1.05f, 0.55f, 0f));

        var ring = new Sprite2D
        {
            Texture = GetFallbackRingTexture(),
            Material = additiveMat,
            Scale = Vector2.One * 0.22f,
            SelfModulate = palette.Bright,
        };
        BurstRoot.AddChild(ring);
        TaskHelper.RunSafely(AnimateFallbackSpriteAsync(ring, 0.22f, 0.82f, 0.30f, 0f));

        var flare = new Sprite2D
        {
            Texture = GetFallbackFlareTexture(),
            Material = additiveMat,
            Scale = Vector2.One * 0.72f,
            SelfModulate = palette.Core,
        };
        BurstRoot.AddChild(flare);
        TaskHelper.RunSafely(AnimateFallbackSpriteAsync(flare, 0.72f, 0.05f, 0.18f, 1.4f));
        return true;
    }

    private async Task AnimateFallbackSpriteAsync(Sprite2D sprite, float startScale, float endScale, float duration, float spinSpeed)
    {
        float elapsed = 0f;
        Color startColor = sprite.SelfModulate;
        while (elapsed < duration && GodotObject.IsInstanceValid(this) && GodotObject.IsInstanceValid(sprite) && IsInsideTree())
        {
            SceneTree? tree = GetTree();
            if (tree == null)
            {
                break;
            }

            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            if (!GodotObject.IsInstanceValid(this) || !GodotObject.IsInstanceValid(sprite) || !IsInsideTree())
            {
                return;
            }

            if (Paused)
            {
                continue;
            }

            float dt = (float)GetProcessDeltaTime();
            elapsed += dt;
            float t = Mathf.Clamp(elapsed / duration, 0f, 1f);
            float easeOut = 1f - (1f - t) * (1f - t);
            sprite.Scale = Vector2.One * Mathf.Lerp(startScale, endScale, easeOut);
            sprite.Rotation += spinSpeed * dt;
            sprite.SelfModulate = new Color(startColor.R, startColor.G, startColor.B, startColor.A * (1f - t));
        }

        if (GodotObject.IsInstanceValid(sprite))
        {
            sprite.QueueFree();
        }
    }

    private static Texture2D GetFallbackHaloTexture()
    {
        if (_fallbackHaloTex != null)
        {
            return _fallbackHaloTex;
        }

        var grad = new Gradient();
        grad.SetColor(0, new Color(1f, 1f, 1f, 1f));
        grad.SetColor(1, new Color(1f, 1f, 1f, 0f));
        grad.AddPoint(0.32f, new Color(1f, 1f, 1f, 0.55f));
        _fallbackHaloTex = new GradientTexture2D
        {
            Width = 256,
            Height = 256,
            Fill = GradientTexture2D.FillEnum.Radial,
            FillFrom = new Vector2(0.5f, 0.5f),
            FillTo = new Vector2(1.0f, 0.5f),
            Gradient = grad,
        };
        return _fallbackHaloTex;
    }

    // 启用预览光剑回退时取消注释
    // private static Texture2D GetFallbackSpikeTexture()
    // {
    //     if (_fallbackSpikeTex != null) return _fallbackSpikeTex;
    //     const int width = 256, height = 96;
    //     Image img = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
    //     float halfH = height * 0.5f;
    //     for (int y = 0; y < height; y++)
    //     {
    //         float ny = Mathf.Abs((y - halfH) / halfH);
    //         for (int x = 0; x < width; x++)
    //         {
    //             float nx = x / (float)(width - 1);
    //             float profile = nx < 0.25f ? nx / 0.25f : Mathf.Pow(1f - (nx - 0.25f) / 0.75f, 1.35f);
    //             if (ny >= profile || profile <= 0.001f) continue;
    //             float core = Mathf.Pow(1f - ny / profile, 1.4f);
    //             img.SetPixel(x, y, new Color(1f, 1f, 1f, core));
    //         }
    //     }
    //     _fallbackSpikeTex = ImageTexture.CreateFromImage(img);
    //     return _fallbackSpikeTex;
    // }

    private static Texture2D GetFallbackRingTexture()
    {
        if (_fallbackRingTex != null)
        {
            return _fallbackRingTex;
        }

        const int size = 256;
        Image img = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float dist = Mathf.Abs(r - 0.78f);
                if (dist >= 0.14f)
                {
                    continue;
                }

                float alpha = Mathf.Pow(1f - dist / 0.14f, 2f);
                img.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        _fallbackRingTex = ImageTexture.CreateFromImage(img);
        return _fallbackRingTex;
    }

    private static Texture2D GetFallbackFlareTexture()
    {
        if (_fallbackFlareTex != null)
        {
            return _fallbackFlareTex;
        }

        const int size = 256;
        Image img = Image.CreateEmpty(size, size, false, Image.Format.Rgba8);
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float ax = Mathf.Abs((x - half) / half);
                float ay = Mathf.Abs((y - half) / half);
                float cross = Mathf.Exp(-ax * 14f) * Mathf.Exp(-ay * 2.4f)
                            + Mathf.Exp(-ay * 14f) * Mathf.Exp(-ax * 2.4f);
                float core = Mathf.Exp(-(ax * ax + ay * ay) * 28f);
                float alpha = Mathf.Clamp(cross + core, 0f, 1f);
                if (alpha > 0.005f)
                {
                    img.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
        }

        _fallbackFlareTex = ImageTexture.CreateFromImage(img);
        return _fallbackFlareTex;
    }
}
