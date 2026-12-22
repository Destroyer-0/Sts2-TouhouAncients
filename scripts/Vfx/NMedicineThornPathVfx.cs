using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 梅蒂欣「光荣的荆棘路」攻击特效：地面荆棘蔓延、目标破土棘藤缠绕与自身荆棘环绕。
/// </summary>
public partial class NMedicineThornPathVfx : Node2D
{
    public const string VineCastSfx = "event:/sfx/enemy/enemy_attacks/vine_shambler/vine_shambler_cast";

    private const string VineShamblerVfxPath = "res://scenes/vfx/monsters/vine_shambler_vines/vine_shambler_vines_vfx.tscn";
    private const string EntangledMainTexPath = "res://images/vfx/ui/card/afflictions/entangled/ui_card_entangled_main.png";
    private const string EntangledMainMatPath = "res://materials/vfx/ui/card/afflictions/entangled/vfx_ui_card_affliction_entangled_main.tres";
    private const string EntangledLeafTexPath = "res://images/vfx/ui/card/afflictions/entangled/ui_card_entangled_leaf.png";
    private const string EntangledLeafMatPath = "res://materials/vfx/ui/card/afflictions/entangled/vfx_ui_card_affliction_entangled_leaves.tres";
    private const string GroundSpikeTexPath = "res://images/vfx/ground_spike.png";

    private const int PathClusterCount = 5;

    // 偏毒紫暗红：与棕色藤蔓贴图相乘后呈暗紫红荆棘色
    private static readonly Color VineFrontTint = new(0.62f, 0.26f, 0.92f, 1f);
    private static readonly Color VineBackTint = new(0.42f, 0.16f, 0.65f, 1f);
    private static readonly Color VineDirtTint = new(0.55f, 0.25f, 0.68f, 0.9f);
    private static readonly Color TaintedWrapTint = new(0.76f, 0.22f, 0.86f, 1f);
    private static readonly Color SelfAuraTint = new(0.84f, 0.24f, 0.68f, 1f);
    private static readonly Color LeafTint = new(0.70f, 0.95f, 0.78f, 1f);
    private static readonly Color SpikeFrontTint = new(0.72f, 0.16f, 0.66f, 0.95f);
    private static readonly Color SpikeAltTint = new(0.86f, 0.22f, 0.56f, 0.95f);
    private static readonly Color SpikeBackTint = new(0.32f, 0.06f, 0.34f, 0.85f);

    private enum Mode
    {
        Path,
        Impact,
        SelfAura,
    }

    private readonly TaskCompletionSource _impacted = new();
    private CancellationTokenSource? _cts;
    private Mode _mode;
    private Vector2 _origin;
    private List<Vector2> _targetBases = [];
    private Vector2 _creatureCenter;
    private Vector2 _creatureBase;
    private Vector2 _hitboxSize;
    private bool _shouldShake;

    /// <summary>地面荆棘蔓延到达目标瞬间完成，供伤害结算对齐。</summary>
    public Task Impacted => _impacted.Task;

    /// <summary>在战斗特效层创建并挂载地面荆棘蔓延节点。</summary>
    public static NMedicineThornPathVfx? SpawnPath(Creature attacker, IReadOnlyList<Creature> targets)
    {
        if (TestMode.IsOn)
            return null;

        Control? container = NCombatRoom.Instance?.CombatVfxContainer;
        NCreature? attackerNode = attacker.GetCreatureNode();
        if (container == null || attackerNode == null || !GodotObject.IsInstanceValid(attackerNode))
            return null;

        List<Vector2> bases = new(targets.Count);
        foreach (Creature target in targets)
        {
            if (target.IsDead)
                continue;
            NCreature? targetNode = target.GetCreatureNode();
            if (targetNode != null && GodotObject.IsInstanceValid(targetNode))
                bases.Add(targetNode.GetBottomOfHitbox());
        }

        if (bases.Count == 0)
            return null;

        NMedicineThornPathVfx vfx = new()
        {
            _mode = Mode.Path,
            _origin = attackerNode.GetBottomOfHitbox(),
            _targetBases = bases,
        };
        container.AddChildSafely(vfx);
        return vfx;
    }

    /// <summary>为单个受击目标创建命中时的破土荆棘与扭动缠绕特效。</summary>
    public static Node2D? CreateImpactForTarget(Creature target)
    {
        if (TestMode.IsOn)
            return null;

        NCreature? targetNode = target.GetCreatureNode();
        if (targetNode == null || !GodotObject.IsInstanceValid(targetNode))
            return null;

        return new NMedicineThornPathVfx
        {
            _mode = Mode.Impact,
            _creatureBase = targetNode.GetBottomOfHitbox(),
            _creatureCenter = targetNode.VfxSpawnPosition,
            _hitboxSize = targetNode.Hitbox.Size,
            _shouldShake = LocalContext.IsMe(target),
        };
    }

    /// <summary>在梅蒂欣自身叠加荆棘时播放毒紫荆棘环绕呼应特效。</summary>
    public static void PlaySelfThornsAura(Creature owner)
    {
        if (TestMode.IsOn)
            return;

        Control? container = NCombatRoom.Instance?.CombatVfxContainer ?? owner.GetVfxContainer();
        NCreature? ownerNode = owner.GetCreatureNode();
        if (container == null || ownerNode == null || !GodotObject.IsInstanceValid(ownerNode))
            return;

        NMedicineThornPathVfx vfx = new()
        {
            _mode = Mode.SelfAura,
            _creatureBase = ownerNode.GetBottomOfHitbox(),
            _creatureCenter = ownerNode.VfxSpawnPosition,
            _hitboxSize = ownerNode.Hitbox.Size,
        };
        container.AddChildSafely(vfx);
    }

    public override void _Ready()
    {
        _cts = new CancellationTokenSource();
        TaskHelper.RunSafely(RunWithCancelGuardAsync(_cts.Token));
    }

    private async Task RunWithCancelGuardAsync(CancellationToken ct)
    {
        try
        {
            await (_mode switch
            {
                Mode.Path => RunPathAsync(ct),
                Mode.Impact => RunImpactAsync(ct),
                _ => RunSelfAuraAsync(ct),
            });
        }
        catch (System.OperationCanceledException)
        {
            _impacted.TrySetResult();
        }
    }

    public override void _ExitTree()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
        _impacted.TrySetResult();
    }

    private async Task RunPathAsync(CancellationToken ct)
    {
        Texture2D? spikeTex = LoadTexture(GroundSpikeTexPath);
        if (spikeTex == null)
        {
            _impacted.TrySetResult();
            this.QueueFreeSafely();
            return;
        }

        for (int i = 0; i < PathClusterCount; i++)
        {
            if (ct.IsCancellationRequested || !GodotObject.IsInstanceValid(this))
                return;

            float progress = Mathf.Lerp(0.16f, 0.92f, i / (float)(PathClusterCount - 1));
            float sizeScale = Mathf.Lerp(0.52f, 1.05f, progress);

            foreach (Vector2 targetBase in _targetBases)
            {
                Vector2 pos = _origin.Lerp(targetBase, progress);
                bool movingRight = targetBase.X >= _origin.X;
                SpawnSpikeCluster(spikeTex, pos, movingRight, sizeScale);
            }

            await Cmd.CustomScaledWait(0.03f, 0.052f, cancellationToken: ct);
        }

        _impacted.TrySetResult();
        await Cmd.CustomScaledWait(0.32f, 0.55f, cancellationToken: ct);
        if (GodotObject.IsInstanceValid(this))
            this.QueueFreeSafely();
    }

    private async Task RunImpactAsync(CancellationToken ct)
    {
        SpawnTintedVineShambler(_creatureBase);

        if (_shouldShake)
            NGame.Instance?.ScreenShake(ShakeStrength.Weak, ShakeDuration.Short);

        SpawnEntangledWrap(_creatureCenter, _hitboxSize, TaintedWrapTint, holdSeconds: 0.42f);
        SpawnLeafBurst(_creatureCenter, count: 7);
        SpawnImpactSpikes(_creatureBase);

        await Cmd.CustomScaledWait(0.75f, 1.15f, cancellationToken: ct);
        if (GodotObject.IsInstanceValid(this))
            this.QueueFreeSafely();
    }

    private async Task RunSelfAuraAsync(CancellationToken ct)
    {
        SpawnEntangledWrap(_creatureCenter, _hitboxSize * 0.92f, SelfAuraTint, holdSeconds: 0.36f);

        Texture2D? spikeTex = LoadTexture(GroundSpikeTexPath);
        if (spikeTex != null)
        {
            SpawnSpike(spikeTex, _creatureBase + new Vector2(-58f, 6f), movingRight: false, 0.58f, SpikeBackTint, 0.42f);
            SpawnSpike(spikeTex, _creatureBase + new Vector2(-30f, 10f), movingRight: false, 0.72f, SpikeAltTint, 0.48f);
            SpawnSpike(spikeTex, _creatureBase + new Vector2(30f, 10f), movingRight: true, 0.72f, SpikeFrontTint, 0.48f);
            SpawnSpike(spikeTex, _creatureBase + new Vector2(58f, 6f), movingRight: true, 0.58f, SpikeBackTint, 0.42f);
        }

        await Cmd.CustomScaledWait(0.62f, 0.92f, cancellationToken: ct);
        if (GodotObject.IsInstanceValid(this))
            this.QueueFreeSafely();
    }

    private void SpawnSpikeCluster(Texture2D spikeTex, Vector2 basePos, bool movingRight, float scale)
    {
        float jitterY = Rng.Chaotic.NextFloat(-6f, 8f);
        float dir = movingRight ? 1f : -1f;

        SpawnSpike(spikeTex, basePos + new Vector2(-dir * 16f, jitterY - 4f), movingRight, scale * 0.82f, SpikeBackTint, 0.46f);
        SpawnSpike(spikeTex, basePos + new Vector2(0f, jitterY + 4f), movingRight, scale, SpikeFrontTint, 0.50f);
        SpawnSpike(spikeTex, basePos + new Vector2(dir * 20f, jitterY + 2f), movingRight, scale * 0.68f, SpikeAltTint, 0.44f);
    }

    private void SpawnImpactSpikes(Vector2 basePos)
    {
        Texture2D? spikeTex = LoadTexture(GroundSpikeTexPath);
        if (spikeTex == null)
            return;

        SpawnSpike(spikeTex, basePos + new Vector2(-72f, 6f), movingRight: false, 0.85f, SpikeBackTint, 0.56f);
        SpawnSpike(spikeTex, basePos + new Vector2(-34f, 12f), movingRight: false, 1.05f, SpikeFrontTint, 0.62f);
        SpawnSpike(spikeTex, basePos + new Vector2(34f, 12f), movingRight: true, 1.05f, SpikeAltTint, 0.62f);
        SpawnSpike(spikeTex, basePos + new Vector2(72f, 6f), movingRight: true, 0.85f, SpikeBackTint, 0.56f);
    }

    private void SpawnSpike(Texture2D texture, Vector2 globalPos, bool movingRight, float scale, Color tint, float duration)
    {
        Sprite2D spike = new()
        {
            Texture = texture,
            Offset = new Vector2(0f, -53f),
            FlipH = movingRight,
            Modulate = tint,
            Skew = Mathf.DegToRad(movingRight ? Rng.Chaotic.NextFloat(10f, 24f) : Rng.Chaotic.NextFloat(-24f, -10f)),
        };

        float widthScale = scale * Rng.Chaotic.NextFloat(0.72f, 1.05f);
        float heightScale = scale * Rng.Chaotic.NextFloat(0.9f, 1.32f);
        spike.Scale = new Vector2(widthScale * 0.7f, 0.04f);

        AddChild(spike);
        spike.GlobalPosition = globalPos;

        Tween tween = spike.CreateTween();
        tween.TweenProperty(spike, "scale", new Vector2(widthScale, heightScale), 0.09f)
            .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Back);
        tween.TweenInterval(duration * 0.35f);
        tween.TweenProperty(spike, "scale", new Vector2(widthScale * 0.55f, 0.05f), duration * 0.55f)
            .SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        tween.Parallel().TweenProperty(spike, "modulate:a", 0f, duration * 0.55f)
            .SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
    }

    /// <summary>复用藤蔓蹒跚者的前后双层 Spine 破土藤蔓并在入树前同时染色。</summary>
    private static void SpawnTintedVineShambler(Vector2 targetBase)
    {
        // NVineShamblerVinesVfx._Ready 会直接访问 NCombatRoom.Instance.BackCombatVfxContainer，图鉴等场景须跳过
        NCombatRoom? room = NCombatRoom.Instance;
        if (room?.CombatVfxContainer == null || room.BackCombatVfxContainer == null)
            return;
        if (!ResourceLoader.Exists(VineShamblerVfxPath))
            return;

        Node2D vines = PreloadManager.Cache.GetScene(VineShamblerVfxPath)
            .Instantiate<Node2D>(PackedScene.GenEditState.Disabled);

        if (vines.GetNodeOrNull<CanvasItem>("VinesFront") is { } front)
            front.Modulate = VineFrontTint;
        if (vines.GetNodeOrNull<CanvasItem>("VinesBackScene/VinesBack") is { } back)
            back.Modulate = VineBackTint;

        foreach (string dirtName in new[] { "DirtBlast1", "DirtBlast3", "VinesBackScene/DirtBlast2", "VinesBackScene/DirtBlast4" })
        {
            if (vines.GetNodeOrNull<CanvasItem>(dirtName) is { } dirt)
                dirt.Modulate = VineDirtTint;
        }

        room.CombatVfxContainer.AddChildSafely(vines);
        vines.GlobalPosition = targetBase;
    }

    private void SpawnEntangledWrap(Vector2 center, Vector2 hitboxSize, Color tint, float holdSeconds)
    {
        Texture2D? mainTex = LoadTexture(EntangledMainTexPath);
        if (mainTex == null)
            return;

        ShaderMaterial? mainMat = LoadMaterial(EntangledMainMatPath);

        // 原版贴图为 1024x1024，按受击框尺寸等比缩放到紧贴角色两侧
        float refHeight = Mathf.Max(hitboxSize.Y, 200f);
        float baseScale = Mathf.Clamp(refHeight / 680f, 0.28f, 0.46f);
        Vector2 startScale = new(baseScale * 1.28f, baseScale * 1.12f);
        Vector2 tightScale = new(baseScale * 0.94f, baseScale * 0.96f);
        Vector2 endScale = new(baseScale * 1.15f, baseScale * 1.06f);

        Sprite2D wrap = new()
        {
            Texture = mainTex,
            Material = mainMat,
            TextureRepeat = TextureRepeatEnum.Enabled,
            Scale = startScale,
            Modulate = new Color(tint.R, tint.G, tint.B, 0f),
        };
        AddChild(wrap);
        wrap.GlobalPosition = center;

        Tween tween = wrap.CreateTween();
        tween.TweenProperty(wrap, "scale", tightScale, 0.14f)
            .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Back);
        tween.Parallel().TweenProperty(wrap, "modulate:a", 1f, 0.10f)
            .SetEase(Tween.EaseType.Out);
        tween.TweenInterval(holdSeconds);
        tween.TweenProperty(wrap, "scale", endScale, 0.34f)
            .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        tween.Parallel().TweenProperty(wrap, "modulate:a", 0f, 0.34f)
            .SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
    }

    private void SpawnLeafBurst(Vector2 center, int count)
    {
        Texture2D? leafTex = LoadTexture(EntangledLeafTexPath);
        if (leafTex == null)
            return;

        ShaderMaterial? leafMat = LoadMaterial(EntangledLeafMatPath);

        for (int i = 0; i < count; i++)
        {
            float angle = Rng.Chaotic.NextFloat(0f, Mathf.Tau);
            Vector2 startOffset = new(
                Mathf.Cos(angle) * Rng.Chaotic.NextFloat(22f, 70f),
                Mathf.Sin(angle) * Rng.Chaotic.NextFloat(18f, 88f));
            Vector2 drift = new(
                Mathf.Cos(angle) * Rng.Chaotic.NextFloat(55f, 130f),
                Mathf.Sin(angle) * Rng.Chaotic.NextFloat(30f, 85f) + Rng.Chaotic.NextFloat(25f, 70f));

            float scale = Rng.Chaotic.NextFloat(0.24f, 0.40f);
            float duration = Rng.Chaotic.NextFloat(0.45f, 0.78f);

            Sprite2D leaf = new()
            {
                Texture = leafTex,
                Material = leafMat,
                TextureRepeat = TextureRepeatEnum.Enabled,
                Rotation = Rng.Chaotic.NextFloat(-Mathf.Pi, Mathf.Pi),
                Scale = Vector2.One * scale,
                Modulate = LeafTint,
            };
            AddChild(leaf);
            leaf.GlobalPosition = center + startOffset;

            Tween tween = leaf.CreateTween().SetParallel(true);
            tween.TweenProperty(leaf, "global_position", center + startOffset + drift, duration)
                .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
            tween.TweenProperty(leaf, "rotation", leaf.Rotation + Rng.Chaotic.NextFloat(-2.4f, 2.4f), duration)
                .SetEase(Tween.EaseType.Out);
            tween.TweenProperty(leaf, "modulate:a", 0f, duration * 0.6f)
                .SetDelay(duration * 0.4f).SetEase(Tween.EaseType.In);
        }
    }

    private static Texture2D? LoadTexture(string path) =>
        ResourceLoader.Exists(path) ? ResourceLoader.Load<Texture2D>(path, null, ResourceLoader.CacheMode.Reuse) : null;

    private static ShaderMaterial? LoadMaterial(string path) =>
        ResourceLoader.Exists(path) ? ResourceLoader.Load<ShaderMaterial>(path, null, ResourceLoader.CacheMode.Reuse) : null;
}
