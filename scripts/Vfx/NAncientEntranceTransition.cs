using Godot;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace TouhouAncients.Scripts.Vfx;

public partial class NAncientEntranceTransition : ColorRect
{
    private float elapsed;
    private float speed;
    private bool blocksInput;
    private DreamEntrance? dream;
    internal float Duration { get; private init; }
    internal const float LeadIn = .15f;
    public static void Play(Control room, int style)
    {
        if (!TouhouAncientsConfig.EnableEntranceAnimation) return;
        if (room.GetNodeOrNull("TouhouAncientEntrance") != null) return;
        if (style == 15) { foreach (var child in room.FindChildren("*", "TextureRect", true, false)) { if (child is TextureRect image && image.IsVisibleInTree() && image.Texture?.ResourcePath.Contains("FutatsuiwaMamizou") == true) { style = image.Texture.ResourcePath.Contains("Mamizou2") ? 16 : 15; break; } } }
        var node = Create(room, style);
        if (node == null) return;
        node.speed = Mathf.Clamp(TouhouAncientsConfig.EntranceAnimationSpeed, 1f, 2f);
        node.MouseFilter = MouseFilterEnum.Stop;
        node.blocksInput = true;
        NHotkeyManager.Instance?.AddBlockingScreen(node);
        node.SetProcess(true);
    }

    // F6 预览由时间轴驱动，不访问游戏配置与热键管理器。
    internal static NAncientEntranceTransition? Create(Control room, int style)
    {
        var mat = style == 18 ? NLeaveDreamDissolve.CreateInkDissolveMaterial() : CreateEntranceMaterial(style);
        if (mat == null) return null;
        var node = new NAncientEntranceTransition
        {
            Duration = style switch
            {
                18 or 19 => 3.2f - LeadIn,
                7 or 17 => 3.8f,
                10 => 3.6f,
                1 or 5 or 9 or 14 or 15 or 16 => 3.5f,
                _ => 3.3f
            },
            Name = "TouhouAncientEntrance", MouseFilter = MouseFilterEnum.Ignore, ZIndex = 100
        };
        room.AddChild(node);
        node.SetProcess(false);
        node.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        if (style == 18)
        {
            node.Color = Colors.Transparent;
            node.dream = new DreamEntrance(node, mat);
        }
        else
        {
            node.Material = mat;
        }
        node.UpdateFrame(0f);
        if (style is 5 or 19)
            node.AddChild(new BackBufferCopy
            {
                Name = style == 5 ? "SeijaRoomCapture" : "AkyuuRoomCapture",
                CopyMode = BackBufferCopy.CopyModeEnum.Viewport, ZIndex = -1
            });
        return node;
    }

    private static ShaderMaterial? CreateEntranceMaterial(int style)
    {
        var shader = ResourceLoader.Load<Shader>($"res://shaders/ancient_entrances/entrance_{style:D2}.gdshader");
        if (shader == null) return null;
        var mat = new ShaderMaterial { Shader = shader }; mat.SetShaderParameter("progress", 0f);
        if (style == 19) mat.SetShaderParameter("paper_noise", ResourceLoader.Load<Texture2D>("res://shaders/noise-perlin-512x512-seed97175.toolszone.net.png"));
        if (style == 17) mat.SetShaderParameter("rose_atlas_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/rose_atlas.png"));
        if (style == 17) mat.SetShaderParameter("rose_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/blue_rose.png"));
        if (style == 0) mat.SetShaderParameter("glyph_tex", ResourceLoader.Load<Texture2D>("res://shaders/博丽字体.png"));
        if (style == 10) mat.SetShaderParameter("bat_tex", ResourceLoader.Load<Texture2D>("res://shaders/bat.png"));
        if (style == 0) mat.SetShaderParameter("leaf_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/maple_leaf.png"));
        if (style is 2 or 3 or 10) { mat.SetShaderParameter("moon_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/moon.jpg")); mat.SetShaderParameter("light_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/light_01.png")); }
        if (style == 11) { mat.SetShaderParameter("butterfly_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/butterfly.svg")); mat.SetShaderParameter("light_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/light_01.png")); }
        if (style is 4 or 5 or 9 or 10 or 14 or 15 or 16 or 17) { mat.SetShaderParameter("flame_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/flame_01.png")); mat.SetShaderParameter("smoke_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/smoke_04.png")); mat.SetShaderParameter("light_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/light_01.png")); mat.SetShaderParameter("moon_tex", ResourceLoader.Load<Texture2D>("res://images/vfx/ancient_entrances/moon.jpg")); }

        return mat;
    }
    public override void _Process(double delta)
    {
        elapsed += (float)delta * speed;
        Seek(elapsed, speed);
        if (elapsed >= LeadIn + Duration) QueueFree();
    }

    internal void Seek(float seconds, float playbackSpeed) =>
        UpdateFrame(Mathf.Clamp((seconds - LeadIn) / Duration, 0f, 1f), playbackSpeed);

    private void UpdateFrame(float p, float playbackSpeed = 0f)
    {
        if (dream != null)
        {
            dream.UpdateFrame(p, Size, playbackSpeed);
            return;
        }
        var mat = (ShaderMaterial)Material; mat.SetShaderParameter("progress", p);
        var size = GetViewportRect().Size; mat.SetShaderParameter("aspect_ratio", size.X / Mathf.Max(1, size.Y));
    }
    // 房间被提前替换时也要解锁，否则热键会一直被屏蔽。
    public override void _ExitTree()
    {
        if (blocksInput) NHotkeyManager.Instance?.RemoveBlockingScreen(this);
    }
}











