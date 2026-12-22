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
/// 梅蒂欣「光荣的荆棘路」攻击特效：破土泥尘与贴地棘藤蔓延、目标破土缠绕与自身荆棘环绕。
/// </summary>
public partial class NMedicineThornPathVfx : Node2D
{
    public const string VineCastSfx = "event:/sfx/enemy/enemy_attacks/vine_shambler/vine_shambler_cast";

    private const string VineShamblerVfxPath = "res://scenes/vfx/monsters/vine_shambler_vines/vine_shambler_vines_vfx.tscn";
    private const string VineDirtTexPath = "res://images/vfx/monsters/vine_shambler/vine_shambler_vine_dirt.png";
    private const string EntangledMainTexPath = "res://images/vfx/ui/card/afflictions/entangled/ui_card_entangled_main.png";
    private const string EntangledMainMatPath = "res://materials/vfx/ui/card/afflictions/entangled/vfx_ui_card_affliction_entangled_main.tres";
    private const string EntangledLeafTexPath = "res://images/vfx/ui/card/afflictions/entangled/ui_card_entangled_leaf.png";
    private const string EntangledLeafMatPath = "res://materials/vfx/ui/card/afflictions/entangled/vfx_ui_card_affliction_entangled_leaves.tres";

    private const int PathWaveCount = 5;

    // 偏毒紫暗红：与棕色藤蔓贴图相乘后呈暗紫红荆棘色
    private static readonly Color VineFrontTint = new(0.62f, 0.26f, 0.92f, 1f);
    private static readonly Color VineBackTint = new(0.42f, 0.16f, 0.65f, 1f);
    private static readonly Color VineDirtTint = new(0.55f, 0.25f, 0.68f, 0.9f);
    private static readonly Color PathVineTint = new(0.66f, 0.18f, 0.78f, 0.85f);
    private static readonly Color PathDirtTint = new(0.46f, 0.24f, 0.52f, 0.88f);
    private static readonly Color SelfAuraTint = new(0.84f, 0.24f, 0.68f, 1f);
    private static readonly Color LeafTint = new(0.70f, 0.95f, 0.78f, 1f);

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

    /// <summary>地面棘藤蔓延到达目标瞬间完成，供伤害结算对齐。</summary>
    public Task Impacted => _impacted.Task;

    /// <summary>在战斗特效层创建并挂载地面棘藤蔓延节点。</summary>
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
        Texture2D? dirtTex = LoadTexture(VineDirtTexPath);
        Texture2D? vineTex = LoadTexture(EntangledMainTexPath);
        ShaderMaterial? vineMat = LoadMaterial(EntangledMainMatPath);

        if (dirtTex == null && vineTex == null)
        {
            _impacted.TrySetResult();
            this.QueueFreeSafely();
            return;
        }

        for (int i = 0; i < PathWaveCount; i++)
        {
            if (ct.IsCancellationRequested || !GodotObject.IsInstanceValid(this))
                return;

            float progress = Mathf.Lerp(0.15f, 0.90f, i / (float)(PathWaveCount - 1));
            float intensity = Mathf.Lerp(0.70f, 1.15f, progress);

            foreach (Vector2 targetBase in _targetBases)
            {
                Vector2 pos = _origin.Lerp(targetBase, progress);
                float dir = targetBase.X >= _origin.X ? 1f : -1f;

                if (vineTex != null)
                    SpawnGroundVineWisp(vineTex, vineMat, pos, dir, intensity);
                if (dirtTex != null)
                    SpawnDirtPuff(dirtTex, pos, dir, count: 4, intensity);
                if (i % 2 == 1)
                    SpawnLeafBurst(pos + new Vector2(0f, -14f), count: 2, spreadScale: 0.55f);
            }

            await Cmd.CustomScaledWait(0.032f, 0.055f, cancellationToken: ct);
        }

        _impacted.TrySetResult();
        await Cmd.CustomScaledWait(0.45f, 0.72f, cancellationToken: ct);
        if (GodotObject.IsInstanceValid(this))
            this.QueueFreeSafely();
    }

    private async Task RunImpactAsync(CancellationToken ct)
    {
        SpawnTintedVineShambler(_creatureBase);

        if (_shouldShake)
            NGame.Instance?.ScreenShake(ShakeStrength.Weak, ShakeDuration.Short);

        SpawnLeafBurst(_creatureCenter, count: 7, spreadScale: 1f);

        await Cmd.CustomScaledWait(0.75f, 1.15f, cancellationToken: ct);
        if (GodotObject.IsInstanceValid(this))
            this.QueueFreeSafely();
    }

    private async Task RunSelfAuraAsync(CancellationToken ct)
    {
        SpawnEntangledWrap(_creatureCenter, _hitboxSize * 0.92f, SelfAuraTint, holdSeconds: 0.36f);
        SpawnLeafBurst(_creatureCenter, count: 4, spreadScale: 0.7f);

        Texture2D? vineTex = LoadTexture(EntangledMainTexPath);
        if (vineTex != null)
            SpawnGroundVineWisp(vineTex, LoadMaterial(EntangledMainMatPath), _creatureBase, dir: 0f, intensity: 0.9f);

        await Cmd.CustomScaledWait(0.62f, 0.92f, cancellationToken: ct);
        if (GodotObject.IsInstanceValid(this))
            this.QueueFreeSafely();
    }

    private void SpawnGroundVineWisp(Texture2D vineTex, ShaderMaterial? vineMat, Vector2 basePos, float dir, float intensity)
    {
        // 原图 1024x1024 为竖向双藤，旋转 90° 后 X 控制贴地厚度、Y 控制水平延伸长度
        float thickness = 0.075f * intensity;
        float length = 0.21f * intensity;
        Vector2 startPos = basePos + new Vector2(-dir * 12f, Rng.Chaotic.NextFloat(-6f, 6f));
        Vector2 endPos = startPos + new Vector2(dir * 32f, Rng.Chaotic.NextFloat(-4f, 4f));

        Sprite2D wisp = new()
        {
            Texture = vineTex,
            Material = vineMat,
            TextureRepeat = TextureRepeatEnum.Enabled,
            Rotation = Mathf.Pi * 0.5f + Rng.Chaotic.NextFloat(-0.08f, 0.08f),
            Scale = new Vector2(thickness * 0.5f, length * 0.65f),
            Modulate = new Color(PathVineTint.R, PathVineTint.G, PathVineTint.B, 0f),
        };
        AddChild(wisp);
        wisp.GlobalPosition = startPos;

        // 位移独立于淡入淡出链，避免把整段步骤时长拉长到位移结束之后
        Tween moveTween = wisp.CreateTween();
        moveTween.TweenProperty(wisp, "global_position", endPos, 0.50f)
            .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);

        Tween tween = wisp.CreateTween();
        tween.TweenProperty(wisp, "scale", new Vector2(thickness, length), 0.14f)
            .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Cubic);
        tween.Parallel().TweenProperty(wisp, "modulate:a", PathVineTint.A, 0.12f)
            .SetEase(Tween.EaseType.Out);
        tween.TweenInterval(0.08f);
        tween.TweenProperty(wisp, "modulate:a", 0f, 0.28f)
            .SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        tween.Parallel().TweenProperty(wisp, "scale", new Vector2(thickness * 0.65f, length * 1.12f), 0.28f)
            .SetEase(Tween.EaseType.Out);
    }

    private void SpawnDirtPuff(Texture2D dirtTex, Vector2 basePos, float dir, int count, float intensity)
    {
        for (int i = 0; i < count; i++)
        {
            float scale = Rng.Chaotic.NextFloat(0.24f, 0.44f) * intensity;
            float riseTime = Rng.Chaotic.NextFloat(0.14f, 0.22f);
            float fallTime = Rng.Chaotic.NextFloat(0.18f, 0.28f);
            float totalTime = riseTime + fallTime;

            Vector2 startPos = basePos + new Vector2(
                Rng.Chaotic.NextFloat(-24f, 24f),
                Rng.Chaotic.NextFloat(-4f, 8f));
            float peakY = startPos.Y - Rng.Chaotic.NextFloat(26f, 64f) * intensity;
            float endX = startPos.X + dir * Rng.Chaotic.NextFloat(12f, 44f) + Rng.Chaotic.NextFloat(-28f, 28f);
            float endY = startPos.Y + Rng.Chaotic.NextFloat(4f, 16f);

            Sprite2D clod = new()
            {
                Texture = dirtTex,
                Rotation = Rng.Chaotic.NextFloat(-Mathf.Pi, Mathf.Pi),
                Scale = Vector2.One * scale,
                Modulate = new Color(PathDirtTint.R, PathDirtTint.G, PathDirtTint.B, 0f),
            };
            AddChild(clod);
            clod.GlobalPosition = startPos;

            Tween driftTween = clod.CreateTween().SetParallel(true);
            driftTween.TweenProperty(clod, "global_position:x", endX, totalTime)
                .SetEase(Tween.EaseType.Out);
            driftTween.TweenProperty(clod, "rotation", clod.Rotation + Rng.Chaotic.NextFloat(-3.5f, 3.5f), totalTime);

            Tween arcTween = clod.CreateTween();
            arcTween.TweenProperty(clod, "global_position:y", peakY, riseTime)
                .SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
            arcTween.Parallel().TweenProperty(clod, "modulate:a", PathDirtTint.A, 0.05f);
            arcTween.TweenProperty(clod, "global_position:y", endY, fallTime)
                .SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
            arcTween.Parallel().TweenProperty(clod, "modulate:a", 0f, fallTime)
                .SetEase(Tween.EaseType.In);
            arcTween.Parallel().TweenProperty(clod, "scale", Vector2.One * (scale * 0.4f), fallTime);
        }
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

    private void SpawnLeafBurst(Vector2 center, int count, float spreadScale)
    {
        Texture2D? leafTex = LoadTexture(EntangledLeafTexPath);
        if (leafTex == null)
            return;

        ShaderMaterial? leafMat = LoadMaterial(EntangledLeafMatPath);

        for (int i = 0; i < count; i++)
        {
            float angle = Rng.Chaotic.NextFloat(0f, Mathf.Tau);
            Vector2 startOffset = new Vector2(
                Mathf.Cos(angle) * Rng.Chaotic.NextFloat(22f, 70f),
                Mathf.Sin(angle) * Rng.Chaotic.NextFloat(18f, 88f)) * spreadScale;
            Vector2 drift = new Vector2(
                Mathf.Cos(angle) * Rng.Chaotic.NextFloat(55f, 130f),
                Mathf.Sin(angle) * Rng.Chaotic.NextFloat(30f, 85f) + Rng.Chaotic.NextFloat(25f, 70f)) * spreadScale;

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
