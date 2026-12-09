using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using TouhouAncients.Scripts.relics;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 幻灭三叉戟 UFO 宠物的视觉、环绕旋转与未名妖魔发光控制脚本。
/// </summary>
public partial class UfoPetVisuals : NCreatureVisuals
{
    private const float OrbitSpeed = 2.0f;
    protected const float MinRadiusX = 115f;
    protected const float RadiusY = 34f;
    private const float BobAmplitude = 8f;
    private const float DepthScaleAmount = 0.16f;
    private const float TiltAmount = 0.12f;

    // 无变身演出兜底节奏：等待选牌后延续+收敛再按黑雾尾段时长淡出
    private const float GlowFadeInSeconds = 0.16f;
    private const float FallbackHoldAfterReleaseSeconds = 1.10f;
    private const float DefaultGlowFadeOutSeconds = 1.15f;
    private const float VoidFormScale = 0.38f;

    private const string VoidFormScenePath = "res://scenes/vfx/forms/void/vfx_void_form_idle_vfx.tscn";
    private const string BurstGlowScenePath = "res://scenes/vfx/common/vfx_common_glow.tscn";
    private const string BurstRingScenePath = "res://scenes/vfx/common/vfx_common_ring_polar_a.tscn";
    private const string BurstFlareScenePath = "res://scenes/vfx/common/vfx_common_clean_flare_1.tscn";

    // 启用 VoidForm 光剑时取消注释
    // private static readonly StringName ParamLut = new("lut");

    protected readonly record struct GlowPalette(Color Deep, Color Bright, Color Core);

    private enum GlowPhase
    {
        Idle,
        Active,
        Releasing,
        FadingOut,
    }

    /// <summary>红/蓝/绿三色飞碟皮肤名，与 DisillusionTrident.SkinOptions 保持一致。</summary>
    public static readonly string[] SkinOptions = ["red", "blue", "green"];

    private AnimatedSprite2D? _sprite;
    private Vector2 _baseSpriteScale = new(0.33f, 0.33f);
    private string _skin = SkinOptions[0];
    private bool _skinConfigured;
    private float _angle;
    private float _depthScale = 1f;
    private bool _isInFront = true;
    private CanvasItem? _ownerNode;

    private Node2D? _glowRoot;
    private Node2D? _voidFormRoot;
    private Sprite2D? _voidGlowSprite;
    private GpuParticles2D? _voidConstellation;
    private GpuParticles2D? _voidRays;
    private GpuParticles2D? _voidShardsFront;
    private GpuParticles2D? _voidShardsBack;
    private bool _voidEmitting;
    private ParticleProcessMaterial? _voidShardsMaterial;
    // 启用 VoidForm 光剑时取消注释
    // private readonly List<Node2D> _voidSpikePivots = [];
    // private ShaderMaterial? _voidSpikeMaterial;

    private Node2D? _burstRoot;
    private GlowPhase _glowPhase;
    private float _glowIntensity;
    private float _glowElapsed;
    private float _phaseElapsed;
    private float _fadeStartIntensity;
    private float _fadeOutDuration = DefaultGlowFadeOutSeconds;

    /// <summary>当前飞碟皮肤名（red / blue / green）。</summary>
    public string Skin => _skin;

    /// <summary>当前是否处于发光或淡出阶段。</summary>
    public bool IsGlowing => _glowPhase != GlowPhase.Idle;

    protected virtual bool IsPlaybackPaused => false;

    protected float DepthScale => _depthScale;

    protected Node2D? GlowRoot => _glowRoot;

    protected Node2D? BurstRoot => _burstRoot;

    protected bool HasVoidFormVisuals => _voidFormRoot != null && GodotObject.IsInstanceValid(_voidFormRoot);

    public void SetSkin(string skin)
    {
        _skin = skin;
        _skinConfigured = true;
        PlayCurrentSkin();
        ApplyGlowColor();
    }

    /// <summary>触发对应飞碟颜色的瞬时爆发与虚空形态换色持续发光。</summary>
    public void StartGlow()
    {
        if (!GodotObject.IsInstanceValid(this) || !IsInsideTree())
        {
            return;
        }

        EnsureGlowLayers();
        _glowPhase = GlowPhase.Active;
        _phaseElapsed = 0f;
        if (_glowIntensity <= 0.001f)
        {
            _glowElapsed = 0f;
        }

        if (_glowRoot != null && GodotObject.IsInstanceValid(_glowRoot))
        {
            _glowRoot.Visible = true;
        }

        EnsureTrailEmittersOrder();
        SetTrailEmittersVisible(true);
        ApplyGlowColor();
        SetVoidFormEmitting(true, restart: true);
        SpawnCastBurst(ResolveGlowPalette(_skin));
    }

    /// <summary>立刻开始按指定时长平滑淡出（用于与 RestoreHostVisual 同步收尾）。</summary>
    public void StartFadeOut(float durationSeconds = DefaultGlowFadeOutSeconds)
    {
        if (_glowPhase == GlowPhase.Idle)
        {
            return;
        }

        if (durationSeconds <= 0.001f)
        {
            StopGlowImmediate();
            return;
        }

        _glowPhase = GlowPhase.FadingOut;
        _phaseElapsed = 0f;
        _fadeStartIntensity = Mathf.Max(_glowIntensity, 0.01f);
        _fadeOutDuration = durationSeconds;
        SetVoidFormEmitting(false, restart: false);
    }

    /// <summary>无变身演出时的兜底释放：短暂延续后按默认时长平滑淡出。</summary>
    public void ReleaseGlow()
    {
        if (_glowPhase == GlowPhase.Active)
        {
            _glowPhase = GlowPhase.Releasing;
            _phaseElapsed = 0f;
            _fadeOutDuration = DefaultGlowFadeOutSeconds;
        }
    }

    /// <summary>立即中止发光并恢复飞碟默认外观。</summary>
    public virtual void StopGlowImmediate()
    {
        _glowPhase = GlowPhase.Idle;
        _glowIntensity = 0f;
        _phaseElapsed = 0f;
        SetVoidFormEmitting(false, restart: false);
        SetTrailEmittersVisible(false);
        if (_glowRoot != null && GodotObject.IsInstanceValid(_glowRoot))
        {
            _glowRoot.Visible = false;
        }
        if (_sprite != null && GodotObject.IsInstanceValid(_sprite))
        {
            _sprite.SelfModulate = Colors.White;
        }
        if (_burstRoot != null && GodotObject.IsInstanceValid(_burstRoot))
        {
            foreach (Node child in _burstRoot.GetChildren())
            {
                child.QueueFree();
            }
        }
    }

    public override void _Ready()
    {
        base._Ready();

        _sprite = Body as AnimatedSprite2D;
        if (_sprite != null)
        {
            _baseSpriteScale = _sprite.Scale;
        }

        if (!_skinConfigured && GetParent() is NCreature petNode)
        {
            string? relicSkin = TryResolveOwnerRelicSkin(petNode);
            if (!string.IsNullOrEmpty(relicSkin))
            {
                _skin = relicSkin;
            }
        }

        PlayCurrentSkin();
        UpdateOrbit();
    }

    public override void _ExitTree()
    {
        FreeDetachedNode(ref _voidShardsFront);
        FreeDetachedNode(ref _voidShardsBack);
        base._ExitTree();
    }

    public override void _Process(double delta)
    {
        if (IsPlaybackPaused)
        {
            return;
        }

        float dt = (float)delta;
        _angle = (_angle + OrbitSpeed * dt) % Mathf.Tau;
        UpdateOrbit();
        UpdateGlow(dt);
    }

    private void PlayCurrentSkin()
    {
        if (_sprite == null || !GodotObject.IsInstanceValid(_sprite))
        {
            return;
        }

        string animName = _skin switch
        {
            "blue" => "idle_blue",
            "green" => "idle_green",
            _ => "idle_red",
        };
        _sprite.Play(animName);
    }

    protected virtual void UpdateOrbit()
    {
        if (GetParent() is not NCreature petNode || !GodotObject.IsInstanceValid(petNode))
        {
            return;
        }

        NCreature? ownerNode = petNode.Entity.PetOwner?.Creature.GetCreatureNode();
        if (ownerNode == null || !GodotObject.IsInstanceValid(ownerNode))
        {
            return;
        }

        Vector2 ownerScale = ownerNode.Visuals.Scale;
        Vector2 localCenter = ownerNode.Visuals.VfxSpawnPosition.Position;
        if (localCenter == Vector2.Zero)
        {
            localCenter = ownerNode.Visuals.Bounds.Position + ownerNode.Visuals.Bounds.Size * 0.5f;
        }

        Vector2 orbitCenter = ownerNode.Position + localCenter * ownerScale;
        float radiusX = Mathf.Max(MinRadiusX, ownerNode.Visuals.Bounds.Size.X * 0.55f * Mathf.Abs(ownerScale.X));
        float radiusY = RadiusY * Mathf.Abs(ownerScale.Y);
        ApplyOrbitTransform(petNode, ownerNode, orbitCenter, radiusX, radiusY);
    }

    protected void ApplyOrbitTransform(CanvasItem mover, CanvasItem ownerNode, Vector2 orbitCenter, float radiusX, float radiusY)
    {
        float cos = Mathf.Cos(_angle);
        float sin = Mathf.Sin(_angle);
        float bob = Mathf.Sin(_angle * 2f) * BobAmplitude;

        Vector2 targetPos = orbitCenter + new Vector2(cos * radiusX, sin * radiusY + bob);
        if (mover is Control control)
        {
            control.Position = targetPos;
        }
        else if (mover is Node2D node2D)
        {
            node2D.Position = targetPos;
        }

        _depthScale = 1f + sin * DepthScaleAmount;
        if (_sprite != null && GodotObject.IsInstanceValid(_sprite))
        {
            _sprite.Scale = _baseSpriteScale * _depthScale;
            _sprite.Rotation = -sin * TiltAmount;
        }

        if (_glowRoot != null && GodotObject.IsInstanceValid(_glowRoot))
        {
            _glowRoot.Scale = Vector2.One * _depthScale;
        }

        if (_burstRoot != null && GodotObject.IsInstanceValid(_burstRoot))
        {
            _burstRoot.Scale = Vector2.One * _depthScale;
        }

        // 用同容器内子节点次序而非 ZIndex 实现前后遮挡，避免受背景/VFX 层级影响
        _ownerNode = ownerNode;
        _isInFront = sin >= 0f;
        UpdateSiblingOrder(mover, ownerNode, shouldBeInFront: _isInFront);
        SyncTrailEmitters();
    }

    protected virtual void EnsureGlowLayers()
    {
        if (_glowRoot == null || !GodotObject.IsInstanceValid(_glowRoot))
        {
            _glowRoot = new Node2D
            {
                Name = "UfoGlowLayers",
                Visible = false,
                Scale = Vector2.One * _depthScale,
            };

            // 置于索引 0（飞碟精灵之后），保持与飞碟一致的同容器前后遮挡
            AddChild(_glowRoot);
            MoveChild(_glowRoot, 0);

            TryAttachVoidFormVisuals(_glowRoot);
        }

        if (_burstRoot == null || !GodotObject.IsInstanceValid(_burstRoot))
        {
            _burstRoot = new Node2D
            {
                Name = "UfoGlowBursts",
                Scale = Vector2.One * _depthScale,
            };
            AddChild(_burstRoot);
        }
    }

    private void TryAttachVoidFormVisuals(Node2D parent)
    {
        if (!ResourceLoader.Exists(VoidFormScenePath))
        {
            return;
        }

        PackedScene scene = PreloadManager.Cache.GetScene(VoidFormScenePath);
        if (scene.Instantiate(PackedScene.GenEditState.Disabled) is not Node2D voidFormRoot)
        {
            return;
        }

        voidFormRoot.Scale = Vector2.One * VoidFormScale;
        parent.AddChild(voidFormRoot);
        // 停掉原版 NVoidFormVfx 与骨骼跟随脚本，避免覆盖自定义配色、位置与淡出曲线
        voidFormRoot.SetProcess(false);
        voidFormRoot.SetPhysicsProcess(false);

        Node2D? centerPivot = voidFormRoot.GetNodeOrNull<Node2D>("center_pivot");
        if (centerPivot != null)
        {
            centerPivot.SetProcess(false);
            centerPivot.SetPhysicsProcess(false);
            centerPivot.Position = Vector2.Zero;
        }

        _voidFormRoot = voidFormRoot;
        _voidGlowSprite = voidFormRoot.GetNodeOrNull<Sprite2D>("center_pivot/vfx_void_form_idle_glow");
        _voidConstellation = voidFormRoot.GetNodeOrNull<GpuParticles2D>("center_pivot/power_active_vfx/vfx_starry_impact_constellation_small");
        _voidRays = voidFormRoot.GetNodeOrNull<GpuParticles2D>("center_pivot/power_active_vfx/vfx_common_ray");
        GpuParticles2D? rawShards = voidFormRoot.GetNodeOrNull<GpuParticles2D>("center_pivot/power_active_vfx/vfx_ui_epoch_unlock_chain_shards");

        if (_voidConstellation != null)
        {
            _voidConstellation.LocalCoords = true;
        }
        if (_voidRays != null)
        {
            _voidRays.LocalCoords = true;
        }
        if (rawShards != null)
        {
            SetupSplitTrailEmitters(rawShards);
        }

        Node2D? spikesContainer = voidFormRoot.GetNodeOrNull<Node2D>("center_pivot/vfx_void_form_spikes_container");
        if (spikesContainer != null)
        {
            spikesContainer.Visible = false;
            // 启用 VoidForm 光剑时删掉上面 Visible = false 并取消以下注释
            // _voidSpikePivots.Clear();
            // _voidSpikeMaterial = null;
            // foreach (Node child in spikesContainer.GetChildren())
            // {
            //     if (child is not Node2D spikePivot) continue;
            //     _voidSpikePivots.Add(spikePivot);
            //     Sprite2D? spikeGfx = spikePivot.GetNodeOrNull<Sprite2D>("pivot/vfx_void_form_spike_gfx");
            //     if (spikeGfx == null) continue;
            //     if (_voidSpikeMaterial == null && spikeGfx.Material is ShaderMaterial sharedSpikeMat)
            //         _voidSpikeMaterial = (ShaderMaterial)sharedSpikeMat.Duplicate();
            //     if (_voidSpikeMaterial != null)
            //         spikeGfx.Material = _voidSpikeMaterial;
            // }
        }

        SetVoidFormEmitting(false, restart: false);
    }

    // 将世界空间光屑拖尾拆成前后两个发射器挂在主人节点下，避免飞碟公转切换层级时残留拖尾跳到黑雾前后
    private void SetupSplitTrailEmitters(GpuParticles2D rawShards)
    {
        if (rawShards.ProcessMaterial is ParticleProcessMaterial sharedShardsMat)
        {
            _voidShardsMaterial = (ParticleProcessMaterial)sharedShardsMat.Duplicate();
            rawShards.ProcessMaterial = _voidShardsMaterial;
        }

        CanvasItem? owner = ResolveOwnerNode();
        if (owner == null)
        {
            rawShards.LocalCoords = true;
            _voidShardsFront = rawShards;
            return;
        }

        rawShards.GetParent()?.RemoveChild(rawShards);
        rawShards.Name = "UfoVoidShardsFront";
        rawShards.LocalCoords = false;
        rawShards.Emitting = false;
        rawShards.Visible = false;

        var backShards = (GpuParticles2D)rawShards.Duplicate();
        backShards.Name = "UfoVoidShardsBack";
        backShards.ProcessMaterial = _voidShardsMaterial;
        backShards.LocalCoords = false;
        backShards.Emitting = false;
        backShards.Visible = false;

        _voidShardsFront = rawShards;
        _voidShardsBack = backShards;
        owner.AddChild(backShards);
        owner.AddChild(rawShards);
        EnsureTrailEmittersOrder();
        SyncTrailEmitters();
    }

    private CanvasItem? ResolveOwnerNode()
    {
        if (_ownerNode != null && GodotObject.IsInstanceValid(_ownerNode))
        {
            return _ownerNode;
        }

        if (GetParent() is NCreature petNode && GodotObject.IsInstanceValid(petNode))
        {
            NCreature? owner = petNode.Entity.PetOwner?.Creature.GetCreatureNode();
            if (owner != null && GodotObject.IsInstanceValid(owner))
            {
                _ownerNode = owner;
                return owner;
            }
        }

        return null;
    }

    private void EnsureTrailEmittersOrder()
    {
        if (_voidShardsBack != null
            && GodotObject.IsInstanceValid(_voidShardsBack)
            && _voidShardsBack.GetParent() is { } backParent)
        {
            backParent.MoveChild(_voidShardsBack, 0);
        }

        if (_voidShardsFront != null
            && GodotObject.IsInstanceValid(_voidShardsFront)
            && _voidShardsFront.GetParent() is { } frontParent
            && frontParent == ResolveOwnerNode())
        {
            frontParent.MoveChild(_voidShardsFront, frontParent.GetChildCount() - 1);
        }
    }

    private void SetTrailEmittersVisible(bool visible)
    {
        if (_voidShardsFront != null && GodotObject.IsInstanceValid(_voidShardsFront))
        {
            _voidShardsFront.Visible = visible;
        }

        if (_voidShardsBack != null && GodotObject.IsInstanceValid(_voidShardsBack))
        {
            _voidShardsBack.Visible = visible;
        }
    }

    private void SyncTrailEmitters()
    {
        if (_voidShardsFront == null && _voidShardsBack == null)
        {
            return;
        }

        bool isDetached = _voidShardsBack != null && GodotObject.IsInstanceValid(_voidShardsBack);
        if (!isDetached)
        {
            if (_voidShardsFront != null && GodotObject.IsInstanceValid(_voidShardsFront))
            {
                _voidShardsFront.Emitting = _voidEmitting;
            }
            return;
        }

        Vector2 worldPos = GlobalPosition;
        Vector2 trailScale = Vector2.One * (VoidFormScale * _depthScale);

        if (_voidShardsFront != null && GodotObject.IsInstanceValid(_voidShardsFront))
        {
            _voidShardsFront.GlobalPosition = worldPos;
            _voidShardsFront.Scale = trailScale;
            _voidShardsFront.Emitting = _voidEmitting && _isInFront;
        }

        if (_voidShardsBack != null && GodotObject.IsInstanceValid(_voidShardsBack))
        {
            _voidShardsBack.GlobalPosition = worldPos;
            _voidShardsBack.Scale = trailScale;
            _voidShardsBack.Emitting = _voidEmitting && !_isInFront;
        }
    }

    private static void FreeDetachedNode(ref GpuParticles2D? node)
    {
        if (node != null && GodotObject.IsInstanceValid(node))
        {
            node.GetParent()?.RemoveChild(node);
            node.QueueFree();
        }
        node = null;
    }

    private void SetVoidFormEmitting(bool emitting, bool restart)
    {
        _voidEmitting = emitting;
        ApplyParticleState(_voidConstellation, emitting, restart);
        ApplyParticleState(_voidRays, emitting, restart);
        if (restart && emitting)
        {
            GpuParticles2D? activeTrail = _isInFront || _voidShardsBack == null ? _voidShardsFront : _voidShardsBack;
            if (activeTrail != null && GodotObject.IsInstanceValid(activeTrail))
            {
                activeTrail.Restart();
            }
        }
        SyncTrailEmitters();
    }

    private static void ApplyParticleState(GpuParticles2D? particles, bool emitting, bool restart)
    {
        if (particles == null || !GodotObject.IsInstanceValid(particles))
        {
            return;
        }

        if (restart)
        {
            particles.Restart();
        }
        particles.Emitting = emitting;
    }

    private void UpdateGlow(float dt)
    {
        if (_glowPhase == GlowPhase.Idle)
        {
            return;
        }

        _glowElapsed += dt;
        _phaseElapsed += dt;

        switch (_glowPhase)
        {
            case GlowPhase.Active:
                _glowIntensity = Mathf.Min(1f, _glowIntensity + dt / GlowFadeInSeconds);
                break;

            case GlowPhase.Releasing:
                _glowIntensity = Mathf.Min(1f, _glowIntensity + dt / GlowFadeInSeconds);
                if (_phaseElapsed >= FallbackHoldAfterReleaseSeconds)
                {
                    _glowPhase = GlowPhase.FadingOut;
                    _phaseElapsed = 0f;
                    _fadeStartIntensity = _glowIntensity;
                    SetVoidFormEmitting(false, restart: false);
                }
                break;

            case GlowPhase.FadingOut:
                float t = Mathf.Clamp(_phaseElapsed / Mathf.Max(_fadeOutDuration, 0.001f), 0f, 1f);
                float inv = 1f - t;
                _glowIntensity = _fadeStartIntensity * inv * inv;
                if (t >= 1f)
                {
                    _glowPhase = GlowPhase.Idle;
                    _glowIntensity = 0f;
                    SetTrailEmittersVisible(false);
                    if (_glowRoot != null && GodotObject.IsInstanceValid(_glowRoot))
                    {
                        _glowRoot.Visible = false;
                    }
                    if (_sprite != null && GodotObject.IsInstanceValid(_sprite))
                    {
                        _sprite.SelfModulate = Colors.White;
                    }
                    return;
                }
                break;
        }

        float pulse = 0.88f + 0.12f * Mathf.Sin(_glowElapsed * 7.5f);
        GlowPalette palette = ResolveGlowPalette(_skin);
        UpdateGlowVisuals(_glowIntensity, pulse, palette);

        if (_sprite != null && GodotObject.IsInstanceValid(_sprite))
        {
            float boost = _glowIntensity * (0.78f + 0.22f * pulse);
            Color litTint = new(
                1f + palette.Bright.R * 0.55f,
                1f + palette.Bright.G * 0.55f,
                1f + palette.Bright.B * 0.55f,
                1f);
            _sprite.SelfModulate = Colors.White.Lerp(litTint, boost);
        }
    }

    protected virtual void UpdateGlowVisuals(float intensity, float pulse, GlowPalette palette)
    {
        if (_voidFormRoot == null || !GodotObject.IsInstanceValid(_voidFormRoot))
        {
            return;
        }

        Color fadeModulate = new(1f, 1f, 1f, intensity);
        _voidFormRoot.Modulate = fadeModulate;
        if (_voidShardsFront != null && GodotObject.IsInstanceValid(_voidShardsFront))
        {
            _voidShardsFront.Modulate = fadeModulate;
        }
        if (_voidShardsBack != null && GodotObject.IsInstanceValid(_voidShardsBack))
        {
            _voidShardsBack.Modulate = fadeModulate;
        }
        // 启用 VoidForm 光剑时取消注释
        // float spikeScale = Mathf.Lerp(0.55f, 1.0f, intensity);
        // foreach (Node2D pivot in _voidSpikePivots)
        // {
        //     if (GodotObject.IsInstanceValid(pivot))
        //         pivot.Scale = Vector2.One * spikeScale;
        // }
    }

    protected virtual void ApplyGlowColor()
    {
        if (!HasVoidFormVisuals)
        {
            return;
        }

        GlowPalette palette = ResolveGlowPalette(_skin);

        if (_voidGlowSprite != null && GodotObject.IsInstanceValid(_voidGlowSprite))
        {
            _voidGlowSprite.SelfModulate = new Color(palette.Deep.R, palette.Deep.G, palette.Deep.B, 0.42f);
        }

        if (_voidConstellation != null && GodotObject.IsInstanceValid(_voidConstellation))
        {
            _voidConstellation.SelfModulate = new Color(palette.Bright.R, palette.Bright.G, palette.Bright.B, 0.32f);
        }

        if (_voidRays != null && GodotObject.IsInstanceValid(_voidRays))
        {
            _voidRays.SelfModulate = new Color(palette.Bright.R, palette.Bright.G, palette.Bright.B, 0.62f);
        }

        if (_voidShardsMaterial != null && GodotObject.IsInstanceValid(_voidShardsMaterial))
        {
            _voidShardsMaterial.ColorInitialRamp = BuildGradientTexture(
                [0f, 1f],
                [palette.Core, palette.Bright],
                useHdr: false);
            _voidShardsMaterial.ColorRamp = BuildGradientTexture(
                [0f, 0.82f],
                [Colors.White, palette.Bright],
                useHdr: true);
        }

        // 启用 VoidForm 光剑时取消注释
        // if (_voidSpikeMaterial != null && GodotObject.IsInstanceValid(_voidSpikeMaterial))
        // {
        //     _voidSpikeMaterial.SetShaderParameter(ParamLut, BuildGradientTexture(
        //         [0.438f, 0.508f, 1.0f],
        //         [palette.Deep, palette.Bright, palette.Core],
        //         useHdr: false));
        // }
    }

    protected virtual bool SpawnCastBurst(GlowPalette palette)
    {
        if (_burstRoot == null || !GodotObject.IsInstanceValid(_burstRoot))
        {
            return false;
        }

        bool spawnedAny = false;
        spawnedAny |= TrySpawnSts2Particle(BurstGlowScenePath, 0.28f, new Color(palette.Bright.R, palette.Bright.G, palette.Bright.B, 0.75f), 1.1f);
        spawnedAny |= TrySpawnSts2Particle(BurstRingScenePath, 0.4f, palette.Bright, 0.5f);
        spawnedAny |= TrySpawnSts2Particle(BurstFlareScenePath, 0.18f, palette.Core, 0.35f);
        return spawnedAny;
    }

    private bool TrySpawnSts2Particle(string scenePath, float scale, Color tint, float cleanupDelay)
    {
        if (_burstRoot == null || !ResourceLoader.Exists(scenePath))
        {
            return false;
        }

        PackedScene scene = PreloadManager.Cache.GetScene(scenePath);
        if (scene.Instantiate(PackedScene.GenEditState.Disabled) is not GpuParticles2D particles)
        {
            return false;
        }

        particles.Scale = Vector2.One * scale;
        particles.SelfModulate = tint;
        particles.LocalCoords = true;
        particles.OneShot = true;
        _burstRoot.AddChild(particles);
        particles.Restart();
        particles.Emitting = true;
        TaskHelper.RunSafely(FreeNodeAfterSecondsAsync(particles, cleanupDelay));
        return true;
    }

    private async Task FreeNodeAfterSecondsAsync(Node node, float seconds)
    {
        float elapsed = 0f;
        while (elapsed < seconds && GodotObject.IsInstanceValid(this) && GodotObject.IsInstanceValid(node) && IsInsideTree())
        {
            SceneTree? tree = GetTree();
            if (tree == null)
            {
                break;
            }

            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            if (!GodotObject.IsInstanceValid(this) || !GodotObject.IsInstanceValid(node) || !IsInsideTree())
            {
                return;
            }

            if (!IsPlaybackPaused)
            {
                elapsed += (float)GetProcessDeltaTime();
            }
        }

        if (GodotObject.IsInstanceValid(node))
        {
            node.QueueFree();
        }
    }

    protected static GlowPalette ResolveGlowPalette(string skin) => skin switch
    {
        "blue" => new GlowPalette(
            Deep: new Color(0.04f, 0.33f, 0.73f, 1f),
            Bright: new Color(0.42f, 0.88f, 1.0f, 1f),
            Core: new Color(0.88f, 1.0f, 1.0f, 1f)),
        "green" => new GlowPalette(
            Deep: new Color(0.06f, 0.62f, 0.24f, 1f),
            Bright: new Color(0.36f, 1.0f, 0.56f, 1f),
            Core: new Color(0.88f, 1.0f, 0.90f, 1f)),
        _ => new GlowPalette(
            Deep: new Color(0.76f, 0.08f, 0.12f, 1f),
            Bright: new Color(1.0f, 0.34f, 0.32f, 1f),
            Core: new Color(1.0f, 0.88f, 0.86f, 1f)),
    };

    private static GradientTexture1D BuildGradientTexture(float[] offsets, Color[] colors, bool useHdr)
    {
        var gradient = new Gradient
        {
            Offsets = offsets,
            Colors = colors,
        };
        return new GradientTexture1D
        {
            Gradient = gradient,
            UseHdr = useHdr,
        };
    }

    // 独立方法避免在 Godot 编辑器预览（未加载 BaseLib）时因 JIT 解析 DisillusionTrident 抛异常
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string? TryResolveOwnerRelicSkin(NCreature petNode) =>
        petNode.Entity.PetOwner?.GetRelic<DisillusionTrident>()?.Skin;

    private static void UpdateSiblingOrder(Node petNode, Node ownerNode, bool shouldBeInFront)
    {
        Node? parent = petNode.GetParent();
        if (parent == null || parent != ownerNode.GetParent())
        {
            return;
        }

        int petIndex = petNode.GetIndex();
        int ownerIndex = ownerNode.GetIndex();
        if ((petIndex > ownerIndex) != shouldBeInFront)
        {
            parent.MoveChild(petNode, ownerIndex);
        }
    }
}
