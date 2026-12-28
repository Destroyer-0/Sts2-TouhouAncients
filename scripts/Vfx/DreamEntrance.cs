using Godot;

namespace TouhouAncients.Scripts.Vfx;

internal sealed class DreamEntrance
{
    private const string Art = "res://images/vfx/ancient_entrances/";
    private const string BubblesPath = "res://scenes/vfx/dream_bubbles.tscn";
    private readonly ShaderMaterial _dissolve;
    private readonly ColorRect _curtain = new() { Color = Colors.Black, MouseFilter = Control.MouseFilterEnum.Ignore };
    private readonly GpuParticles2D _bubbles = GD.Load<PackedScene>(BubblesPath).Instantiate<GpuParticles2D>();
    private readonly ShaderMaterial _process;
    private readonly float _duration;
    private bool _started;
    private readonly Sprite2D[] _sheep = new Sprite2D[4];

    public DreamEntrance(NAncientEntranceTransition overlay, ShaderMaterial dissolve)
    {
        // 只合成黑幕和精灵，溶解时下面的事件房间保持清晰。
        _dissolve = dissolve;
        _dissolve.SetShaderParameter("anchor_to_screen", true);
        var group = new CanvasGroup { Material = dissolve };
        overlay.AddChild(group);
        group.AddChild(_curtain);
        _duration = overlay.Duration;
        _process = (ShaderMaterial)_bubbles.ProcessMaterial;
        _bubbles.Emitting = false;
        _bubbles.Visible = false;
        group.AddChild(_bubbles);

        var wool = GD.Load<Texture2D>(Art + "dream_sheep.png");
        for (int i = 0; i < _sheep.Length; i++)
        {
            _sheep[i] = new Sprite2D { Texture = wool, FlipH = i % 2 != 0 };
            group.AddChild(_sheep[i]);
        }
    }

    public void UpdateFrame(float p, Vector2 size, float speed)
    {
        if (_curtain.Size != size)
        {
            _curtain.Size = size;
            _process.SetShaderParameter("field_size", size);
            _bubbles.VisibilityRect = new Rect2(Vector2.Zero, size).Grow(size.Y * .25f);
        }

        if (p <= 0f || p >= 1f)
        {
            _bubbles.Visible = false;
            _bubbles.Emitting = false;
            _started = false;
        }
        else
        {
            _bubbles.SpeedScale = speed;
            if (!_started)
            {
                _bubbles.Visible = true;
                _bubbles.Restart();
                _started = true;
            }
        }

        float seconds = p * _duration;
        float unit = Mathf.Min(size.Y, size.X * .75f);
        for (int i = 0; i < _sheep.Length; i++)
        {
            var sheep = _sheep[i];
            float side = sheep.FlipH ? 1f : -1f;
            float t = (seconds - .75f - i * .15f) / .78f;
            sheep.Visible = t >= 0f && t < 1f;
            if (!sheep.Visible) continue;
            float arc = 4f * t * (1f - t);
            float diameter = unit * (i < 2 ? .274f : .228f);
            float x = Mathf.Lerp(size.X * .5f + diameter, unit * (i < 2 ? .03f : .10f), t);
            float y = Mathf.Lerp(size.Y * .86f, size.Y + diameter, t) - size.Y * (.72f - i * .05f) * arc;
            sheep.Scale = Vector2.One * (diameter / 128f);
            sheep.Position = new Vector2(size.X * .5f + side * x, y);
            sheep.Rotation = side * (.45f - 1.1f * t);
        }

        float fade = Mathf.Clamp((p - .65f) / .35f, 0f, 1f);
        _dissolve.SetShaderParameter("threshold", 1f - fade);
    }
}
