using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 未名妖魔变身演出：打出后立刻开始黑雾与故障变身，在选牌期间持续循环随机角色，
/// 收到 <see cref="Release"/> 后短暂延续，再切回玩家本体并将背后黑雾向外晕开消散。
/// </summary>
public partial class NNamelessYoukaiMorphVfx : Node2D
{
    private const string NodeName = "NamelessYoukaiMorphVfx";
    private const string MorphShaderPath = "res://shaders/nameless_youkai_morph.gdshader";
    private const string BackMistScenePath = "res://scenes/vfx/nameless_youkai_back_mist.tscn";
    private const string IdleAnim = "idle_loop";

    private const int MaxCachedDisguises = 6;
    private const int SpineReadyMaxFrames = 24;
    private const float ReferenceVisualHeight = 270f;
    private const float EntrySeconds = 0.16f;
    private const float FlashSeconds = 0.18f;
    private const float PostReleaseSeconds = 0.75f;
    private const float ReturnSeconds = 0.35f;
    private const float DefaultBackMistLifetime = 1f;
    private const float GlitchStepHz = 24f;

    private static readonly StringName ParamGlitchStrength = new("glitch_strength");
    private static readonly StringName ParamShadowAmount = new("shadow_amount");
    private static readonly StringName ParamGhostAmount = new("ghost_amount");
    private static readonly StringName ParamRgbSplit = new("rgb_split");
    private static readonly StringName ParamGlitchStep = new("glitch_step");
    private static readonly StringName ParamEffectScale = new("effect_scale");
    private static readonly StringName ParamTintModulate = new("tint_modulate");

    private readonly TaskCompletionSource _finished = new();

    private Node2D? _hostVisual;
    private bool _hostHidden;
    private bool _released;
    private bool _cancelled;

    private CanvasGroup _morphGroup = null!;
    private ShaderMaterial? _morphMaterial;
    private GpuParticles2D? _backMistParticles;

    private float _effectScale = 1f;
    private float _visualTime;
    private float _postReleaseElapsed;
    private float _stepOffset;

    /// <summary>演出完成（含收尾晕开）后触发。</summary>
    public Task Finished => _finished.Task;

    /// <summary>预览场景用暂停开关。</summary>
    public bool Paused { get; set; }

    /// <summary>在战斗内对指定玩家生物立刻启动持续变身演出，待选牌结束后调用 <see cref="Release"/>。</summary>
    public static NNamelessYoukaiMorphVfx? Start(Creature creature)
    {
        if (TestMode.IsOn || SaveManager.Instance.PrefsSave.FastMode == FastModeType.Instant)
        {
            return null;
        }

        if (creature.Player is not { } player)
        {
            return null;
        }

        NCreature? creatureNode = NCombatRoom.Instance?.GetCreatureNode(creature);
        if (creatureNode == null || !GodotObject.IsInstanceValid(creatureNode) || !GodotObject.IsInstanceValid(creatureNode.Visuals))
        {
            return null;
        }

        // 重入保护：连打或复制触发时先收尾前一次演出并恢复本体可见性
        if (creatureNode.GetNodeOrNull<NNamelessYoukaiMorphVfx>(NodeName) is { } existing)
        {
            existing.ForceFinishAndRestore();
        }

        List<CharacterModel> candidates = CollectCandidateCharacters(player.UnlockState.Characters, player.Character);
        if (candidates.Count == 0)
        {
            return null;
        }

        Vector2 visualScale = creatureNode.Visuals.Scale;
        float localScale = GetMeanScale(visualScale);
        float screenScale = GetMeanScale(creatureNode.Visuals.GlobalScale);
        Vector2 rawBounds = creatureNode.Visuals.Bounds.Size;
        if (rawBounds.X < 40f || rawBounds.Y < 40f)
        {
            rawBounds = new Vector2(220f, 280f);
        }

        Vector2 centerOffset = creatureNode.Visuals.VfxSpawnPosition.Position * visualScale;
        Vector2 visualSize = rawBounds * visualScale;
        Color visualModulate = creatureNode.Visuals.Modulate;

        var vfx = new NNamelessYoukaiMorphVfx
        {
            Name = NodeName,
            Position = Vector2.Zero,
        };
        vfx.SetupLayers(creatureNode.Visuals, centerOffset, visualSize, localScale, screenScale, visualModulate);

        // 挂在 NCreature 下索引 0（Visuals 之前），保持 ZIndex=0 以免掉到战斗背景 BgContainer 后面
        creatureNode.AddChild(vfx);
        creatureNode.MoveChild(vfx, 0);

        TaskHelper.RunSafely(vfx.RunCombatSequenceAsync(player.Character, candidates, visualScale));
        return vfx;
    }

    /// <summary>供独立预览场景复用同一套持续变身与收尾晕开逻辑。</summary>
    public static NNamelessYoukaiMorphVfx CreateForPreview(
        Node2D hostVisual,
        Node2D? hostClone,
        IReadOnlyList<Node2D> disguiseVisuals,
        Vector2 centerOffset,
        Vector2 visualSize,
        float scaleFactor = 1f)
    {
        float clampedScale = Mathf.Max(scaleFactor, 0.1f);
        var vfx = new NNamelessYoukaiMorphVfx
        {
            Name = NodeName,
            Position = Vector2.Zero,
        };
        vfx.SetupLayers(hostVisual, centerOffset, visualSize, clampedScale, clampedScale, hostVisual.Modulate);
        vfx.Ready += () => TaskHelper.RunSafely(vfx.RunPreparedSequenceAsync(hostClone, disguiseVisuals));
        return vfx;
    }

    /// <summary>通知选牌已结束：短暂延续变身后切回玩家本体并将背后黑雾向外晕开。</summary>
    public void Release()
    {
        _released = true;
    }

    public override void _ExitTree()
    {
        _cancelled = true;
        RestoreHostVisual();
        _finished.TrySetResult();
    }

    /// <summary>立即中止演出、恢复玩家本体并释放特效节点。</summary>
    public void ForceFinishAndRestore()
    {
        _cancelled = true;
        RestoreHostVisual();
        _finished.TrySetResult();
        if (GodotObject.IsInstanceValid(this))
        {
            GetParent()?.RemoveChild(this);
            QueueFree();
        }
    }

    private void SetupLayers(
        Node2D hostVisual,
        Vector2 centerOffset,
        Vector2 visualSize,
        float localScale,
        float screenScale,
        Color visualModulate)
    {
        _hostVisual = hostVisual;
        _effectScale = Mathf.Max(screenScale, 0.1f);
        _stepOffset = (float)GD.RandRange(0.0, 100.0);

        // 子节点顺序控制前后层（全保持 ZIndex=0 以免掉到战斗背景 BgContainer 后面）：
        // 0) 背后持续发射的水墨晕开粒子场景 → 1) 故障变身角色层
        _backMistParticles = CreateBackInkMistParticles(centerOffset, visualSize, visualModulate);
        if (_backMistParticles != null)
        {
            AddChild(_backMistParticles);
        }

        // FitMargin 同步按玩家 Scale 缩放，预留左右切片错位与残影空间
        float margin = Mathf.Max(140f * localScale, 32f);
        _morphGroup = new CanvasGroup
        {
            Name = "MorphGroup",
            FitMargin = margin,
            ClearMargin = margin,
            Visible = false,
            ZIndex = 0,
        };
        Shader? morphShader = ResourceLoader.Load<Shader>(MorphShaderPath);
        if (morphShader != null)
        {
            _morphMaterial = new ShaderMaterial { Shader = morphShader };
            _morphMaterial.SetShaderParameter(ParamEffectScale, _effectScale);
            _morphMaterial.SetShaderParameter(ParamTintModulate, visualModulate);
            _morphGroup.Material = _morphMaterial;
        }
        AddChild(_morphGroup);
    }

    /// <summary>实例化独立可预览/调参的背后水墨粒子场景，只按玩家当前尺寸同比缩放并复制独立材质。</summary>
    private static GpuParticles2D? CreateBackInkMistParticles(
        Vector2 centerOffset,
        Vector2 visualSize,
        Color visualModulate)
    {
        PackedScene? scene = ResourceLoader.Load<PackedScene>(BackMistScenePath);
        if (scene?.Instantiate() is not GpuParticles2D particles) return null;

        float refSide = Mathf.Max(Mathf.Max(visualSize.X, visualSize.Y), 40f);
        float scaleRatio = refSide / ReferenceVisualHeight;
        particles.Position = centerOffset;
        particles.Scale *= scaleRatio;
        particles.Emitting = false;

        // 复制独立 ShaderMaterial，避免联机多个玩家互相覆盖 tint_modulate
        if (particles.Material is ShaderMaterial sharedMat)
        {
            var uniqueMat = (ShaderMaterial)sharedMat.Duplicate();
            uniqueMat.SetShaderParameter(ParamTintModulate, visualModulate);
            particles.Material = uniqueMat;
        }

        return particles;
    }

    private async Task RunCombatSequenceAsync(CharacterModel hostCharacter, List<CharacterModel> disguiseCharacters, Vector2 visualScale)
    {
        try
        {
            NCreatureVisuals? hostClone = TryInstantiateCharacterVisual(hostCharacter, visualScale);
            var disguises = new List<Node2D>(disguiseCharacters.Count);
            var spineNodes = new List<NCreatureVisuals>(disguiseCharacters.Count + 1);

            if (hostClone != null)
            {
                hostClone.Visible = false;
                _morphGroup.AddChild(hostClone);
                spineNodes.Add(hostClone);
            }

            foreach (CharacterModel character in disguiseCharacters)
            {
                NCreatureVisuals? vis = TryInstantiateCharacterVisual(character, visualScale);
                if (vis == null) continue;
                vis.Visible = false;
                _morphGroup.AddChild(vis);
                disguises.Add(vis);
                spineNodes.Add(vis);
            }

            if (disguises.Count == 0)
            {
                return;
            }

            // 先等骨骼异步就绪并切到 idle_loop，避免切换瞬间闪出 bind pose 或空白帧
            await WaitAndPoseSpinesAsync(spineNodes);
            await PlayTimelineAsync(hostClone, disguises);
        }
        finally
        {
            RestoreHostVisual();
            _finished.TrySetResult();
            if (GodotObject.IsInstanceValid(this))
            {
                QueueFree();
            }
        }
    }

    private async Task RunPreparedSequenceAsync(Node2D? hostClone, IReadOnlyList<Node2D> disguises)
    {
        try
        {
            if (hostClone != null)
            {
                hostClone.Visible = false;
                _morphGroup.AddChild(hostClone);
            }

            foreach (Node2D vis in disguises)
            {
                vis.Visible = false;
                _morphGroup.AddChild(vis);
            }

            if (disguises.Count == 0)
            {
                return;
            }

            await PlayTimelineAsync(hostClone, disguises);
        }
        finally
        {
            RestoreHostVisual();
            _finished.TrySetResult();
            if (GodotObject.IsInstanceValid(this))
            {
                QueueFree();
            }
        }
    }

    private async Task PlayTimelineAsync(Node2D? hostClone, IReadOnlyList<Node2D> disguises)
    {
        if (!IsAlive()) return;

        // 阶段 1：打出即刻启动，背后水墨粒子开始发射，本体迅速拉入故障扭曲
        if (_backMistParticles != null) _backMistParticles.Emitting = true;

        if (hostClone != null)
        {
            ShowOnly(hostClone, hostClone, disguises);
            HideHostVisual();
            _morphGroup.Visible = true;
        }

        await DrivePhaseAsync(EntrySeconds, t =>
        {
            float easeIn = t * t;
            SetMorphParams(
                glitch: Mathf.Lerp(0.12f, 1.0f, easeIn),
                shadow: Mathf.Lerp(0.0f, 0.88f, easeIn),
                ghost: Mathf.Lerp(0.18f, 0.95f, easeIn),
                rgb: Mathf.Lerp(0.18f, 1.0f, easeIn));
        });

        if (!IsAlive()) return;

        // 阶段 2：选牌期间持续循环随机变身，收到 Release 后再延续 PostReleaseSeconds 才切回本体
        HideHostVisual();
        _morphGroup.Visible = true;
        var bag = new List<int>(disguises.Count);
        int lastIndex = -1;

        while (IsAlive() && (!_released || _postReleaseElapsed < PostReleaseSeconds))
        {
            int nextIndex = DequeueNextDisguiseIndex(bag, disguises.Count, lastIndex);
            lastIndex = nextIndex;
            ShowOnly(disguises[nextIndex], hostClone, disguises);
            _stepOffset += 17.3f;

            await DrivePhaseAsync(FlashSeconds, t =>
            {
                // U 形脉冲曲线：两端（切换瞬间）强烈撕裂压暗，中段回落以辨认目标角色
                float edgePulse = t < 0.28f
                    ? 1f - t / 0.28f
                    : (t > 0.72f ? (t - 0.72f) / 0.28f : 0f);
                edgePulse *= edgePulse;

                SetMorphParams(
                    glitch: Mathf.Lerp(0.36f, 1.0f, edgePulse),
                    shadow: Mathf.Lerp(0.18f, 0.88f, edgePulse),
                    ghost: Mathf.Lerp(0.58f, 0.96f, edgePulse),
                    rgb: Mathf.Lerp(0.55f, 1.0f, edgePulse));
            });
        }

        if (!IsAlive()) return;

        // 阶段 3：切回玩家本体并收敛故障，进入 ReturnSeconds 即停止发射背后水墨粒子
        if (_backMistParticles != null) _backMistParticles.Emitting = false;
        if (hostClone != null)
        {
            ShowOnly(hostClone, hostClone, disguises);
        }
        else
        {
            _morphGroup.Visible = false;
            RestoreHostVisual();
        }

        await DrivePhaseAsync(ReturnSeconds, t =>
        {
            float inv = 1f - t;
            float invSq = inv * inv;

            SetMorphParams(
                glitch: invSq,
                shadow: invSq * 0.85f,
                ghost: inv * 0.85f,
                rgb: inv * 0.90f);
        });

        _morphGroup.Visible = false;
        RestoreHostVisual();

        // 阶段 4：扣除 ReturnSeconds 已经过的时间，等残留墨团自然晕散后再释放节点
        float lifetime = _backMistParticles != null ? (float)_backMistParticles.Lifetime : DefaultBackMistLifetime;
        float tailSeconds = Mathf.Max(0f, lifetime - ReturnSeconds);
        await DrivePhaseAsync(tailSeconds, _ => { });
    }

    private async Task DrivePhaseAsync(float duration, Action<float> onProgress)
    {
        if (duration <= 0f)
        {
            onProgress(1f);
            return;
        }

        float elapsed = 0f;
        onProgress(0f);
        while (elapsed < duration)
        {
            if (!IsAlive()) return;
            SceneTree? tree = GetTree();
            if (tree == null) return;

            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
            if (!IsAlive()) return;

            if (_backMistParticles != null) _backMistParticles.SpeedScale = Paused ? 0f : 1f;
            if (Paused) continue;

            float dt = (float)GetProcessDeltaTime();
            elapsed += dt;
            _visualTime += dt;
            if (_released)
            {
                _postReleaseElapsed += dt;
            }

            onProgress(Mathf.Min(1f, elapsed / duration));
        }
    }

    private void SetMorphParams(float glitch, float shadow, float ghost, float rgb)
    {
        if (_morphMaterial == null || !GodotObject.IsInstanceValid(_morphMaterial)) return;

        float stepped = Mathf.Floor(_visualTime * GlitchStepHz) + _stepOffset;
        _morphMaterial.SetShaderParameter(ParamGlitchStrength, glitch);
        _morphMaterial.SetShaderParameter(ParamShadowAmount, shadow);
        _morphMaterial.SetShaderParameter(ParamGhostAmount, ghost);
        _morphMaterial.SetShaderParameter(ParamRgbSplit, rgb);
        _morphMaterial.SetShaderParameter(ParamGlitchStep, stepped);
        _morphMaterial.SetShaderParameter(ParamEffectScale, _effectScale);
    }

    private static int DequeueNextDisguiseIndex(List<int> bag, int count, int lastIndex)
    {
        if (bag.Count == 0)
        {
            for (int i = 0; i < count; i++) bag.Add(i);
            bag.UnstableShuffle(Rng.Chaotic);
            // 避免新一轮首项与上一轮末项撞车
            if (lastIndex >= 0 && bag.Count > 1 && bag[0] == lastIndex)
            {
                (bag[0], bag[^1]) = (bag[^1], bag[0]);
            }
        }

        int next = bag[0];
        bag.RemoveAt(0);
        return next;
    }

    private static float GetMeanScale(Vector2 scale) =>
        Mathf.Max((Mathf.Abs(scale.X) + Mathf.Abs(scale.Y)) * 0.5f, 0.1f);

    private static void ShowOnly(Node2D target, Node2D? hostClone, IReadOnlyList<Node2D> disguises)
    {
        if (hostClone != null && GodotObject.IsInstanceValid(hostClone))
        {
            hostClone.Visible = ReferenceEquals(hostClone, target);
        }

        foreach (Node2D vis in disguises)
        {
            if (GodotObject.IsInstanceValid(vis))
            {
                vis.Visible = ReferenceEquals(vis, target);
            }
        }
    }

    private void HideHostVisual()
    {
        if (_hostVisual != null && GodotObject.IsInstanceValid(_hostVisual) && !_hostHidden)
        {
            _hostVisual.Visible = false;
            _hostHidden = true;
        }
    }

    private void RestoreHostVisual()
    {
        if (_hostHidden && _hostVisual != null && GodotObject.IsInstanceValid(_hostVisual))
        {
            _hostVisual.Visible = true;
        }

        _hostHidden = false;
    }

    private bool IsAlive() => !_cancelled && GodotObject.IsInstanceValid(this) && IsInsideTree();

    private static List<CharacterModel> CollectCandidateCharacters(
        IEnumerable<CharacterModel> unlockedCharacters,
        CharacterModel currentCharacter)
    {
        List<CharacterModel> pool = unlockedCharacters
            .Where(c => c.Id != currentCharacter.Id)
            .Distinct()
            .ToList();
        if (pool.Count == 0)
        {
            pool = ModelDb.AllCharacters
                .Where(c => c.Id != currentCharacter.Id)
                .Distinct()
                .ToList();
        }

        if (pool.Count > MaxCachedDisguises)
        {
            pool.UnstableShuffle(Rng.Chaotic);
            pool = pool.Take(MaxCachedDisguises).ToList();
        }

        return pool;
    }

    private static NCreatureVisuals? TryInstantiateCharacterVisual(CharacterModel character, Vector2 visualScale)
    {
        try
        {
            NCreatureVisuals visuals = character.CreateVisuals();
            visuals.Position = Vector2.Zero;
            visuals.Scale = visualScale;
            return visuals;
        }
        catch (Exception ex)
        {
            GD.PushWarning($"NNamelessYoukaiMorphVfx: 创建角色外观失败（{character.Id}）：{ex.Message}");
            return null;
        }
    }

    private async Task WaitAndPoseSpinesAsync(List<NCreatureVisuals> visualsList)
    {
        var pending = new List<MegaSprite>();
        foreach (NCreatureVisuals visuals in visualsList)
        {
            try
            {
                if (visuals.GetCurrentBody() is { } body && body.GetClass() == "SpineSprite")
                {
                    pending.Add(visuals.SpineBody ?? new MegaSprite(body));
                }
            }
            catch (Exception ex)
            {
                GD.PushWarning($"NNamelessYoukaiMorphVfx: 检查 Spine 外观失败：{ex.Message}");
            }
        }

        if (pending.Count == 0) return;

        SceneTree? tree = GetTree();
        if (tree == null) return;

        for (int frame = 0; frame < SpineReadyMaxFrames; frame++)
        {
            if (!IsAlive()) return;
            if (pending.All(s => s.IsAnimationStateReady())) break;
            await ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        }

        foreach (MegaSprite spine in pending)
        {
            try
            {
                if (spine.TryGetAnimationState() is not { } state) continue;
                state.SetAnimation(IdleAnim, loop: true);
                state.Update(0f);
                if (spine.GetSkeleton() is { } skeleton)
                {
                    state.Apply(skeleton);
                }
            }
            catch (Exception ex)
            {
                GD.PushWarning($"NNamelessYoukaiMorphVfx: 设置角色待机动画失败：{ex.Message}");
            }
        }
    }
}
