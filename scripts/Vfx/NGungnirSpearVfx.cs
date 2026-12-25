using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.TestSupport;
using TouhouAncients.Scripts.Patches;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>神枪「冈格尼尔」轨道漂浮节点：节点与粒子参数由 .tscn 驱动，脚本仅负责轨道、时序与显隐。</summary>
public partial class NGungnirSpearVfx : Node2D
{
    public const string ScenePath = "res://scenes/vfx/gungnir_spear.tscn";
    public const string ThrowTrailScenePath = "res://scenes/vfx/gungnir_throw_trail.tscn";
    public const string TrailDustScenePath = "res://scenes/vfx/gungnir_trail_dust.tscn";
    public const string ImpactBurstScenePath = "res://scenes/vfx/gungnir_impact_burst.tscn";
    public const string LaunchRecoilScenePath = "res://scenes/vfx/gungnir_launch_recoil.tscn";
    private const string SelectionReticleScenePath = "res://scenes/ui/selection_reticle.tscn";

    private const double OrbitSpeed = 60.0;

    [Export] public float WindupPullback { get; set; } = 65f;
    [Export] public float WindupDuration { get; set; } = 0.08f;
    [Export] public float FlightDuration { get; set; } = 0.14f;
    [Export] public float RecondenseDelay { get; set; } = 0.78f;
    [Export] public float RemoveDuration { get; set; } = 0.20f;
    [Export] public float TrailBbStep { get; set; } = 160f;
    [Export] public float TrailDustStep { get; set; } = 32f;

    public static IEnumerable<string> AssetPaths =>
    [
        ScenePath,
        ThrowTrailScenePath,
        TrailDustScenePath,
        ImpactBurstScenePath,
        LaunchRecoilScenePath,
        NGungnirImpactShatterVfx.ScenePath,
    ];

    public CardModel Card { get; private set; } = null!;

    public double OrbitProgress { get; set; }

    internal bool IsRemoving { get; private set; }

    internal bool IsPreviewMode { get; set; }

    internal Node? VfxContainerOverride { get; set; }

    private Player? _owner;
    private Path2D _orbitPath = null!;
    private Node2D _spearRoot = null!;
    private Node2D _bobRoot = null!;
    private AnimatedSprite2D _spearSprite = null!;
    private ShaderMaterial? _spearAuraMat;
    private GpuParticles2D _condenseParticles = null!;
    private GpuParticles2D _ambientParticles = null!;
    private Control _hitbox = null!;
    private NSelectionReticle? _selectionReticle;
    private NHoverTipSet? _hoverTip;

    private float _baseSpearScale = 1.15f;
    private Vector2 _targetOrbitPosition;
    private bool _positionedOnOrbit;
    private bool _isBehindCharacter;
    private bool _isFocused;
    private bool _isAttacking;
    private bool _isCondensing;
    private float _bobTime;
    private int _attackSerial;

    private Tween? _moveTween;
    private Tween? _scaleTween;
    private CancellationTokenSource? _sequenceCts;
    private TaskCompletionSource? _pendingImpactTcs;

    private Callable _onTargetingBegan;
    private Callable _onTargetingEnded;
    private bool _connectedTargeting;
    private bool _connectedOwnerDied;
    private bool _connectedCombatEnded;

    /// <summary>按原卡引用查找玩家节点下存活的冈格尼尔视觉节点。</summary>
    public static NGungnirSpearVfx? GetVfxNode(Player player, CardModel card)
    {
        if (player.Creature == null)
            return null;

        CardModel original = card.DupeOf ?? card;
        return NCombatRoom.Instance?.GetCreatureNode(player.Creature)
            ?.GetChildren()
            .OfType<NGungnirSpearVfx>()
            .FirstOrDefault(s => !s.IsRemoving && GodotObject.IsInstanceValid(s) && s.Card == original);
    }

    /// <summary>确保指定冈格尼尔卡牌在玩家身旁已有对应漂浮节点。</summary>
    public static NGungnirSpearVfx? EnsureForCard(Player player, CardModel card)
    {
        if (TestMode.IsOn || player.Creature == null)
            return null;

        CardModel original = card.DupeOf ?? card;
        NCreature? creatureNode = NCombatRoom.Instance?.GetCreatureNode(player.Creature);
        if (creatureNode == null || !GodotObject.IsInstanceValid(creatureNode))
            return null;

        if (GetVfxNode(player, original) is { } existing)
            return existing;

        NGungnirSpearVfx vfx = PreloadManager.Cache.GetScene(ScenePath)
            .Instantiate<NGungnirSpearVfx>(PackedScene.GenEditState.Disabled);
        vfx.Card = original;
        vfx.Position = Vector2.Zero;
        creatureNode.AddChildSafely(vfx);
        GungnirOrbitCoordinator.Redistribute(creatureNode);
        return vfx;
    }

    /// <summary>离线预览用：从场景实例化神枪节点，不依赖 STS2 单例。</summary>
    public static NGungnirSpearVfx? CreateForPreview(Node vfxContainer, double orbitProgress)
    {
        if (!ResourceLoader.Exists(ScenePath)
            || ResourceLoader.Load<PackedScene>(ScenePath) is not { } scene)
            return null;

        NGungnirSpearVfx vfx = scene.Instantiate<NGungnirSpearVfx>(PackedScene.GenEditState.Disabled);
        vfx.IsPreviewMode = true;
        vfx.VfxContainerOverride = vfxContainer;
        vfx.OrbitProgress = orbitProgress;
        return vfx;
    }

    /// <summary>移除指定冈格尼尔卡牌对应的漂浮节点。</summary>
    public static void RemoveForCard(Player player, CardModel card)
    {
        if (TestMode.IsOn)
            return;

        GetVfxNode(player, card)?.RemoveSpear();
    }

    public override void _Ready()
    {
        if (!IsPreviewMode && Card == null)
            IsPreviewMode = true;

        _owner = IsPreviewMode ? null : Card?.Owner;

        _orbitPath = GetNode<Path2D>("%Path");
        _spearRoot = GetNode<Node2D>("SpearRoot");
        _bobRoot = GetNode<Node2D>("SpearRoot/BobRoot");
        _spearSprite = GetNode<AnimatedSprite2D>("SpearRoot/BobRoot/SpearSprite");
        _condenseParticles = GetNode<GpuParticles2D>("SpearRoot/BobRoot/CondenseParticles");
        _ambientParticles = GetNode<GpuParticles2D>("SpearRoot/BobRoot/AmbientParticles");
        _hitbox = GetNode<Control>("SpearRoot/Hitbox");

        _baseSpearScale = _spearSprite.Scale.X;
        _spearAuraMat = _spearSprite.Material as ShaderMaterial;
        _spearSprite.AnimationFinished += OnSpriteAnimationFinished;
        _hitbox.MouseEntered += OnFocused;
        _hitbox.MouseExited += OnUnfocused;
        _hitbox.FocusEntered += OnFocused;
        _hitbox.FocusExited += OnUnfocused;

        if (!IsPreviewMode)
        {
            if (ResourceLoader.Exists(SelectionReticleScenePath)
                && ResourceLoader.Load<PackedScene>(SelectionReticleScenePath) is { } reticleScene)
            {
                _selectionReticle = reticleScene.Instantiate<NSelectionReticle>();
                _selectionReticle.SetAnchorsPreset(Control.LayoutPreset.FullRect);
                _selectionReticle.OffsetLeft = 0f;
                _selectionReticle.OffsetTop = 0f;
                _selectionReticle.OffsetRight = 0f;
                _selectionReticle.OffsetBottom = 0f;
                _hitbox.AddChild(_selectionReticle);
            }

            _onTargetingBegan = Callable.From(OnTargetingBegan);
            _onTargetingEnded = Callable.From(OnTargetingEnded);
            if (NTargetManager.Instance != null && GodotObject.IsInstanceValid(NTargetManager.Instance))
            {
                NTargetManager.Instance.Connect(NTargetManager.SignalName.TargetingBegan, _onTargetingBegan);
                NTargetManager.Instance.Connect(NTargetManager.SignalName.TargetingEnded, _onTargetingEnded);
                _connectedTargeting = true;
            }

            if (_owner?.Creature != null)
            {
                _owner.Creature.Died += OnOwnerDied;
                _connectedOwnerDied = true;
            }

            if (CombatManager.Instance != null)
            {
                CombatManager.Instance.CombatEnded += OnCombatEnded;
                _connectedCombatEnded = true;
            }
        }

        SnapToOrbit();
        StartCondenseAnimation();
    }

    public override void _ExitTree()
    {
        CancelSequence();
        ReleasePendingImpact();
        _moveTween?.Kill();
        _scaleTween?.Kill();
        _moveTween = null;
        _scaleTween = null;

        if (_connectedTargeting && NTargetManager.Instance != null && GodotObject.IsInstanceValid(NTargetManager.Instance))
        {
            if (NTargetManager.Instance.IsConnected(NTargetManager.SignalName.TargetingBegan, _onTargetingBegan))
                NTargetManager.Instance.Disconnect(NTargetManager.SignalName.TargetingBegan, _onTargetingBegan);
            if (NTargetManager.Instance.IsConnected(NTargetManager.SignalName.TargetingEnded, _onTargetingEnded))
                NTargetManager.Instance.Disconnect(NTargetManager.SignalName.TargetingEnded, _onTargetingEnded);
        }
        _connectedTargeting = false;

        if (_connectedOwnerDied && _owner?.Creature != null)
        {
            _owner.Creature.Died -= OnOwnerDied;
        }
        _connectedOwnerDied = false;

        if (_connectedCombatEnded && CombatManager.Instance != null)
        {
            CombatManager.Instance.CombatEnded -= OnCombatEnded;
        }
        _connectedCombatEnded = false;

        RemoveHoverTip();
    }

    public override void _Process(double delta)
    {
        if (IsRemoving)
            return;

        if (!IsPreviewMode && !_isAttacking && (Card.HasBeenRemovedFromState || Card.Pile is not { IsCombatPile: true }))
        {
            RemoveSpear();
            return;
        }

        float bakedLength = _orbitPath.Curve.GetBakedLength();
        if (bakedLength <= 0.001f)
            return;

        if (_hoverTip == null)
        {
            OrbitProgress += OrbitSpeed * delta / bakedLength;
        }

        double wrapped = OrbitProgress % 1.0;
        if (wrapped < 0.0)
            wrapped += 1.0;

        bool behind = wrapped > 0.25 && wrapped < 0.78;
        if (behind != _isBehindCharacter && GetParent() is { } parent)
        {
            _isBehindCharacter = behind;
            int targetIdx = behind ? 0 : parent.GetChildCount() - 1;
            if (IsPreviewMode)
                parent.MoveChild(this, targetIdx);
            else
                parent.MoveChildSafely(this, targetIdx);
        }

        Transform2D sampled = _orbitPath.Curve.SampleBakedWithRotation((float)wrapped * bakedLength);
        _targetOrbitPosition = _orbitPath.GlobalTransform * sampled.Origin;

        if (!_positionedOnOrbit)
        {
            _spearRoot.GlobalPosition = _targetOrbitPosition;
            _positionedOnOrbit = true;
        }

        if (_isAttacking)
            return;

        _spearRoot.GlobalPosition = _spearRoot.GlobalPosition.Lerp(_targetOrbitPosition, Mathf.Clamp((float)delta * 7f, 0f, 1f));
        _bobTime += (float)delta;
        _bobRoot.Position = new Vector2(0f, Mathf.Sin(_bobTime * 2.6f) * 5f);
        _bobRoot.Rotation = Mathf.Sin(_bobTime * 1.9f) * 0.03f;

        if (!_isCondensing)
        {
            float pulse = _baseSpearScale * (1f + Mathf.Sin(_bobTime * 3.2f) * 0.025f);
            _spearSprite.Scale = new Vector2(pulse, pulse);
        }
        else
        {
            _spearSprite.Scale = new Vector2(_baseSpearScale, _baseSpearScale);
        }
    }

    /// <summary>蓄力并掷向目标，在命中瞬间返回供伤害结算同步；后台继续粒子分解并在轨道重凝聚。</summary>
    public Task ThrowAndWaitImpactAsync(Vector2 targetPos)
    {
        if (IsRemoving || !IsInsideTree() || !GodotObject.IsInstanceValid(this))
            return Task.CompletedTask;

        CancelSequence();
        ReleasePendingImpact();
        _moveTween?.Kill();
        _moveTween = null;

        int serial = ++_attackSerial;
        var cts = new CancellationTokenSource();
        _sequenceCts = cts;
        var impactTcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _pendingImpactTcs = impactTcs;

        _isAttacking = true;
        _isCondensing = false;
        _ambientParticles.Emitting = false;
        _bobRoot.Position = Vector2.Zero;
        _bobRoot.Rotation = 0f;
        _spearSprite.Visible = true;
        _spearSprite.Scale = new Vector2(_baseSpearScale, _baseSpearScale);
        _spearSprite.Play("idle");
        _spearAuraMat?.SetShaderParameter("flow_strength", 0.35f);
        UpdateHoverTip();

        if (IsPreviewMode)
            _ = RunThrowSequenceAsync(serial, targetPos, cts.Token, impactTcs);
        else
            _ = TaskHelper.RunSafely(RunThrowSequenceAsync(serial, targetPos, cts.Token, impactTcs));
        return impactTcs.Task;
    }

    /// <summary>平滑缩隐并销毁节点，同时重排剩余环绕物轨道。</summary>
    public void RemoveSpear()
    {
        if (IsRemoving)
            return;

        IsRemoving = true;
        CancelSequence();
        ReleasePendingImpact();
        _moveTween?.Kill();
        _moveTween = null;

        if (GodotObject.IsInstanceValid(_hitbox))
        {
            _hitbox.MouseFilter = Control.MouseFilterEnum.Ignore;
        }
        RemoveHoverTip();

        if (!IsPreviewMode && GetParent() is NCreature parentCreature)
        {
            GungnirOrbitCoordinator.Redistribute(parentCreature, excluding: this);
        }

        _scaleTween?.Kill();
        _scaleTween = CreateTween();
        _scaleTween.TweenProperty(_spearRoot, "scale", Vector2.Zero, RemoveDuration)
            .SetEase(Tween.EaseType.Out)
            .SetTrans(Tween.TransitionType.Cubic);
        _scaleTween.Chain().TweenCallback(IsPreviewMode ? Callable.From(QueueFree) : Callable.From(this.QueueFreeSafely));
    }

    private async Task RunThrowSequenceAsync(int serial, Vector2 targetPos, CancellationToken token, TaskCompletionSource impactTcs)
    {
        try
        {
            Vector2 startPos = _spearRoot.GlobalPosition;
            Vector2 toTarget = targetPos - startPos;
            Vector2 dir = toTarget.LengthSquared() > 1f ? toTarget.Normalized() : Vector2.Right;
            float angle = dir.Angle();
            Vector2 pullPos = startPos - dir * WindupPullback;

            Tween windup = CreateTween();
            _moveTween = windup;
            windup.TweenProperty(_spearRoot, "rotation", angle, WindupDuration * 0.7f);
            windup.Parallel().TweenProperty(_spearRoot, "global_position", pullPos, WindupDuration)
                .SetEase(Tween.EaseType.Out)
                .SetTrans(Tween.TransitionType.Expo);

            if (IsPreviewMode)
                await ToSignal(windup, Tween.SignalName.Finished);
            else
                await windup.AwaitFinished(this);
            if (token.IsCancellationRequested || serial != _attackSerial || IsRemoving || !GodotObject.IsInstanceValid(this))
            {
                impactTcs.TrySetResult();
                return;
            }

            _moveTween = null;
            _spearRoot.Rotation = angle;
            SpawnLaunchRecoil(pullPos, angle);

            float totalDist = pullPos.DistanceTo(targetPos);
            float nextBbDist = 0f;
            float nextDustDist = 0f;
            float elapsed = 0f;

            while (elapsed < FlightDuration)
            {
                float dt;
                if (IsPreviewMode)
                {
                    await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    dt = (float)GetProcessDeltaTime();
                }
                else
                {
                    dt = await this.AwaitProcessFrame(token);
                }

                if (token.IsCancellationRequested || serial != _attackSerial || IsRemoving || !GodotObject.IsInstanceValid(this))
                {
                    impactTcs.TrySetResult();
                    return;
                }

                elapsed = Mathf.Min(FlightDuration, elapsed + dt);
                float t = elapsed / FlightDuration;
                float ease = t * t;
                float traveled = totalDist * ease;
                _spearRoot.GlobalPosition = pullPos + dir * traveled;

                while (nextBbDist <= traveled)
                {
                    SpawnOneShotBbTrail(pullPos + dir * nextBbDist, angle);
                    nextBbDist += TrailBbStep;
                }

                while (nextDustDist <= traveled)
                {
                    SpawnOneShotTrailDust(pullPos + dir * nextDustDist, angle);
                    nextDustDist += TrailDustStep;
                }
            }

            _spearRoot.GlobalPosition = targetPos;
            while (nextBbDist <= totalDist)
            {
                SpawnOneShotBbTrail(pullPos + dir * nextBbDist, angle);
                nextBbDist += TrailBbStep;
            }
            while (nextDustDist <= totalDist)
            {
                SpawnOneShotTrailDust(pullPos + dir * nextDustDist, angle);
                nextDustDist += TrailDustStep;
            }

            impactTcs.TrySetResult();
            if (_pendingImpactTcs == impactTcs)
            {
                _pendingImpactTcs = null;
            }

            if (token.IsCancellationRequested || serial != _attackSerial || IsRemoving || !GodotObject.IsInstanceValid(this))
                return;

            _spearSprite.Visible = false;
            SpawnImpactBurst(targetPos, angle);

            await WaitSecondsAsync(this, RecondenseDelay, IsPreviewMode, token);
            if (token.IsCancellationRequested || serial != _attackSerial || IsRemoving || !GodotObject.IsInstanceValid(this))
                return;

            _spearRoot.GlobalPosition = _targetOrbitPosition;
            _spearRoot.Rotation = 0f;
            _spearSprite.Visible = true;
            _isAttacking = false;
            StartCondenseAnimation();
            UpdateHoverTip();
        }
        catch (Exception ex) when (ex is OperationCanceledException or TaskCanceledException)
        {
            impactTcs.TrySetResult();
        }
        catch
        {
            impactTcs.TrySetResult();
            throw;
        }
    }

    private void StartCondenseAnimation()
    {
        if (IsRemoving || !GodotObject.IsInstanceValid(_spearSprite))
            return;

        _isCondensing = true;
        _ambientParticles.Emitting = false;
        _spearSprite.Visible = true;
        _spearSprite.Scale = new Vector2(_baseSpearScale, _baseSpearScale);
        _spearSprite.Frame = 0;
        _spearSprite.Play("condense");
        _spearAuraMat?.SetShaderParameter("flow_strength", 0.25f);
        _condenseParticles.Restart();
    }

    private void OnSpriteAnimationFinished()
    {
        if (!GodotObject.IsInstanceValid(_spearSprite))
            return;

        if (_spearSprite.Animation == "condense")
        {
            _isCondensing = false;
            _spearSprite.Play("idle");
            _spearAuraMat?.SetShaderParameter("flow_strength", 1.0f);
            if (!_isAttacking && !IsRemoving)
            {
                _ambientParticles.Emitting = true;
            }
        }
    }

    // 每个距离点独立实例化 OneShot 粒子，规避 Godot 4 手动 EmitParticle 的 inactive_time 一锅端清空
    private void SpawnOneShotBbTrail(Vector2 worldPos, float angle)
    {
        Node2D? root = InstantiateInVfxContainer<Node2D>(ThrowTrailScenePath);
        if (root == null)
            return;

        root.ZIndex = 0;
        root.GlobalPosition = worldPos;
        root.Rotation = angle;

        GpuParticles2D? bb = root.GetNodeOrNull<GpuParticles2D>("BbTrailParticles");
        bb?.Restart();
        ScheduleFree(root, (float)(bb?.Lifetime ?? 0.25) + 0.08f);
    }

    private void SpawnOneShotTrailDust(Vector2 worldPos, float angle)
    {
        GpuParticles2D? dust = InstantiateInVfxContainer<GpuParticles2D>(TrailDustScenePath);
        if (dust == null)
            return;

        dust.ZIndex = 0;
        dust.GlobalPosition = worldPos;
        dust.Rotation = angle;
        dust.Restart();
        ScheduleFree(dust, (float)dust.Lifetime + 0.08f);
    }

    private void SpawnLaunchRecoil(Vector2 origin, float angle)
    {
        Node2D? root = InstantiateInVfxContainer<Node2D>(LaunchRecoilScenePath);
        if (root == null)
            return;

        root.ZIndex = 0;
        root.GlobalPosition = origin;
        root.Rotation = angle;

        GpuParticles2D? recoil = root.GetNodeOrNull<GpuParticles2D>("RecoilParticles");
        recoil?.Restart();
        ScheduleFree(root, (float)(recoil?.Lifetime ?? 0.3) + 0.12f);
    }

    private void SpawnImpactBurst(Vector2 targetPos, float angle)
    {
        Node2D? root = InstantiateInVfxContainer<Node2D>(ImpactBurstScenePath);
        if (root == null)
            return;

        root.ZIndex = 0;
        root.GlobalPosition = targetPos;

        GpuParticles2D? dissolve = root.GetNodeOrNull<GpuParticles2D>("DissolveParticles");
        GpuParticles2D? bats = root.GetNodeOrNull<GpuParticles2D>("BatParticles");
        if (dissolve != null)
        {
            dissolve.Rotation = angle;
            dissolve.Restart();
        }
        bats?.Restart();

        float maxLife = Mathf.Max((float)(dissolve?.Lifetime ?? 0.5), (float)(bats?.Lifetime ?? 0.7));
        ScheduleFree(root, maxLife + 0.20f);
    }

    private T? InstantiateInVfxContainer<T>(string scenePath) where T : Node
    {
        Node? container = VfxContainerOverride ?? NCombatRoom.Instance?.CombatVfxContainer;
        if (container == null || !GodotObject.IsInstanceValid(container))
            return null;

        PackedScene? scene = IsPreviewMode
            ? (ResourceLoader.Exists(scenePath) ? ResourceLoader.Load<PackedScene>(scenePath) : null)
            : PreloadManager.Cache.GetScene(scenePath);
        if (scene == null)
            return null;

        T instance = scene.Instantiate<T>(PackedScene.GenEditState.Disabled);
        if (IsPreviewMode)
            container.AddChild(instance);
        else
            container.AddChildSafely(instance);
        return instance;
    }

    private void ScheduleFree(Node node, float seconds)
    {
        if (IsPreviewMode)
            _ = FreeAfterDelayAsync(node, seconds, previewMode: true);
        else
            _ = TaskHelper.RunSafely(FreeAfterDelayAsync(node, seconds, previewMode: false));
    }

    private static async Task WaitSecondsAsync(Node host, float seconds, bool previewMode, CancellationToken token)
    {
        if (previewMode)
        {
            if (host.IsInsideTree())
                await host.ToSignal(host.GetTree().CreateTimer(seconds, processAlways: false), SceneTreeTimer.SignalName.Timeout);
            return;
        }

        await Cmd.Wait(seconds, token);
    }

    private static async Task FreeAfterDelayAsync(Node node, float seconds, bool previewMode)
    {
        if (previewMode)
        {
            if (GodotObject.IsInstanceValid(node) && node.IsInsideTree())
                await node.ToSignal(node.GetTree().CreateTimer(seconds, processAlways: false), SceneTreeTimer.SignalName.Timeout);
            if (GodotObject.IsInstanceValid(node))
                node.QueueFree();
            return;
        }

        await Cmd.Wait(seconds);
        if (GodotObject.IsInstanceValid(node))
        {
            node.QueueFreeSafely();
        }
    }

    private void SnapToOrbit()
    {
        float bakedLength = _orbitPath.Curve.GetBakedLength();
        if (bakedLength <= 0.001f)
            return;

        double wrapped = OrbitProgress % 1.0;
        if (wrapped < 0.0)
            wrapped += 1.0;

        Transform2D sampled = _orbitPath.Curve.SampleBakedWithRotation((float)wrapped * bakedLength);
        _targetOrbitPosition = _orbitPath.GlobalTransform * sampled.Origin;
        _spearRoot.GlobalPosition = _targetOrbitPosition;
        _positionedOnOrbit = true;
    }

    private void OnTargetingBegan()
    {
        if (GodotObject.IsInstanceValid(_hitbox))
            _hitbox.MouseFilter = Control.MouseFilterEnum.Ignore;
        UpdateHoverTip();
    }

    private void OnTargetingEnded()
    {
        if (GodotObject.IsInstanceValid(_hitbox))
            _hitbox.MouseFilter = Control.MouseFilterEnum.Stop;
        UpdateHoverTip();
    }

    private void OnFocused()
    {
        _isFocused = true;
        if (NCombatRoom.Instance?.Ui?.Hand?.InCardPlay != true)
        {
            UpdateHoverTip();
        }
    }

    private void OnUnfocused()
    {
        _isFocused = false;
        UpdateHoverTip();
    }

    private void UpdateHoverTip()
    {
        if (IsPreviewMode)
            return;

        bool selecting = NTargetManager.Instance != null
            && GodotObject.IsInstanceValid(NTargetManager.Instance)
            && NTargetManager.Instance.IsInSelection;

        bool shouldShow = !IsRemoving
            && _isFocused
            && !_isAttacking
            && !selecting
            && GodotObject.IsInstanceValid(_hitbox)
            && _hitbox.MouseFilter != Control.MouseFilterEnum.Ignore;

        if (shouldShow)
        {
            _selectionReticle?.OnSelect();
            if (_hoverTip == null)
            {
                _hoverTip = NHoverTipSet.CreateAndShow(_hitbox, HoverTipFactory.FromCard(Card));
                _hoverTip?.SetGlobalPosition(_hitbox.GlobalPosition + Vector2.Right * _hitbox.Size.X);
            }
        }
        else
        {
            RemoveHoverTip();
        }
    }

    private void RemoveHoverTip()
    {
        if (_selectionReticle != null && GodotObject.IsInstanceValid(_selectionReticle))
            _selectionReticle.OnDeselect();

        if (_hoverTip != null)
        {
            if (GodotObject.IsInstanceValid(_hitbox))
                NHoverTipSet.Remove(_hitbox);
            _hoverTip = null;
        }
    }

    private void OnOwnerDied(Creature _) => RemoveSpear();

    private void OnCombatEnded(CombatRoom _) => RemoveSpear();

    private void CancelSequence()
    {
        if (_sequenceCts == null)
            return;

        _sequenceCts.Cancel();
        _sequenceCts.Dispose();
        _sequenceCts = null;
    }

    private void ReleasePendingImpact()
    {
        _pendingImpactTcs?.TrySetResult();
        _pendingImpactTcs = null;
    }
}
