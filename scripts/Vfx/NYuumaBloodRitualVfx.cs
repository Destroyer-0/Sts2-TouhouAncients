using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.TestSupport;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 饕餮血海仪式：脚底血海 → 冲天血柱 → 巨影 → 血雾 → 尖啸收尾。
/// 牌「狂飨」与尤魔「饕餮盛宴」共用；各段粒子都是独立场景，经 PreloadManager.Cache 取用。
/// </summary>
public partial class NYuumaBloodRitualVfx : Node2D
{
    private const string FloodScenePath = "res://scenes/vfx/yuuma_blood_flood.tscn";
    private const string PoleScenePath = "res://scenes/vfx/yuuma_blood_pole.tscn";
    private const string FinalAttackScenePath = "res://scenes/vfx/yuuma_final_attack.tscn";
    private const string GroundScenePath = "res://scenes/vfx/yuuma_blood_ground.tscn";
    private const string BubbleScenePath = "res://scenes/vfx/yuuma_blood_bubble.tscn";
    private const string AuraScenePath = "res://scenes/vfx/yuuma_blood_aura.tscn";

    private const string FinalAttackAnimIntro = "a";
    private const string FinalAttackAnimLoop = "b";

    /// <summary>打出 → 血柱爆发。</summary>
    private const float PoleDelay = 0.15f;

    private const float PoleGrowDuration = 0.15f;

    /// <summary>血柱满宽保持时长。</summary>
    private const float PoleHoldFast = 0.5f;
    private const float PoleHoldStandard = 0.65f;

    private const float PoleShrinkDuration = 0.15f;

    /// <summary>血柱消失 → 巨影切换到循环帧并起血雾。</summary>
    private const float AuraDelay = 0.15f;

    private const float FadeOutDuration = 1f;

    /// <summary>血海停止发射后整体淡出的时长。</summary>
    private const float FloodFadeDuration = 0.6f;

    /// <summary>vfx_scream 在巨影贴图本地的嘴巴位置（格内坐标 95,51 → 相对脚底锚点）。</summary>
    private static readonly Vector2 ScreamLocalOffset = new(-1f, -62f);

    // 按贴图可见底边与缩放范围补偿，保证后排底边 <= 0、前排底边 >= 0（血柱底部为 y = 0）
    private const float BubbleBackOffsetY = -49f;
    private const float BubbleFrontOffsetY = 40f;
    private const float BoilingFrontOffsetY = 15f;

    private AnimatedSprite2D? _pole;
    private AnimatedSprite2D? _finalAttack;
    private NYuumaBloodParticleField? _ground;
    private NYuumaBloodParticleField? _aura;
    private NYuumaBloodParticleField? _bubbleBack;
    private NYuumaBloodParticleField? _bubbleFront;
    private GpuParticles2D? _boilingFront;

    /// <summary>血海：位于后排最底层，低于玩家与巨影。</summary>
    private NYuumaBloodParticleField? _flood;

    /// <summary>角色前的容器根：巨影 / 血柱 / 前排血泡 / 血雾都挂这里。</summary>
    private Node2D? _frontRoot;

    private float _poleTargetScaleX = 1f;
    private Task? _intro;
    private bool _introFinished;
    private bool _particlesStopped;

    /// <summary>是否播放柱后巨影；尤魔「饕餮盛宴」关掉。</summary>
    public bool PlayFinalAttack { get; init; } = true;

    /// <summary>预览用：指定前排根的容器；为空时找战斗容器，再退回自身子节点。</summary>
    public Node? FrontContainerOverride { get; init; }

    /// <summary>
    /// 在目标脚下创建仪式特效。本节点挂在 Behind 容器（角色背后）放后排粒子；
    /// 需要盖在角色前的部分在 <see cref="EnsureFrontRoot"/> 里另建一根节点。
    /// </summary>
    /// <param name="playFinalAttack">尤魔「饕餮盛宴」只播血海与血柱，不生成柱后巨影。</param>
    public static NYuumaBloodRitualVfx? Create(Creature creature, bool playFinalAttack = true)
    {
        if (TestMode.IsOn)
            return null;

        NCreature? creatureNode = NCombatRoom.Instance?.GetCreatureNode(creature);
        Control? container = NCombatRoom.Instance?.BackCombatVfxContainer
            ?? NCombatRoom.Instance?.CombatVfxContainer;
        if (creatureNode == null || container == null)
            return null;

        NYuumaBloodRitualVfx vfx = new() { PlayFinalAttack = playFinalAttack };
        container.AddChildSafely(vfx);
        vfx.GlobalPosition = creatureNode.GetBottomOfHitbox();
        return vfx;
    }

    public override void _Ready()
    {
        // 后排：血海在最底层（低于玩家与巨影），其上依次是后排血泡、脚底沸腾/泡沫
        _flood = AddChildScene<NYuumaBloodParticleField>(FloodScenePath, this);
        _bubbleBack = AddChildScene<NYuumaBloodParticleField>(BubbleScenePath, this, new Vector2(0f, BubbleBackOffsetY));
        _ground = AddChildScene<NYuumaBloodParticleField>(GroundScenePath, this);
    }

    public override void _ExitTree()
    {
        // 前排根挂在角色前的容器里，不是本节点的子节点，必须自己回收（连带其全部子节点）
        if (_frontRoot != null && GodotObject.IsInstanceValid(_frontRoot))
            _frontRoot.QueueFreeSafely();

        _frontRoot = null;
    }

    /// <summary>
    /// 建角色前的容器根（需本节点已就位，故在开场时而非 _Ready 里创建）。
    /// 子节点顺序即绘制顺序：巨影 → 血柱 → 前排血泡 → 血雾。
    /// </summary>
    private void EnsureFrontRoot()
    {
        if (_frontRoot != null && GodotObject.IsInstanceValid(_frontRoot))
            return;

        Node? container = FrontContainerOverride ?? NCombatRoom.Instance?.CombatVfxContainer;
        _frontRoot = new Node2D { Name = "YuumaBloodRitualFront" };
        if (container != null)
        {
            container.AddChildSafely(_frontRoot);
            _frontRoot.GlobalPosition = GlobalPosition;
        }
        else
        {
            // 战斗外（编辑器预览）退化成自身子节点
            AddChild(_frontRoot);
        }

        _finalAttack = AddChildScene<AnimatedSprite2D>(FinalAttackScenePath, _frontRoot);
        _pole = AddChildScene<AnimatedSprite2D>(PoleScenePath, _frontRoot);
        _bubbleFront = AddChildScene<NYuumaBloodParticleField>(BubbleScenePath, _frontRoot, new Vector2(0f, BubbleFrontOffsetY));
        if (_ground?.GetNodeOrNull<GpuParticles2D>("Boiling")?.Duplicate() is GpuParticles2D boilingFront)
        {
            boilingFront.Name = "BoilingFront";
            boilingFront.Position = new Vector2(0f, BoilingFrontOffsetY);
            _frontRoot.AddChild(boilingFront);
            _boilingFront = boilingFront;
        }
        _aura = AddChildScene<NYuumaBloodParticleField>(AuraScenePath, _frontRoot);

        if (_finalAttack != null)
            _finalAttack.Visible = false;

        if (_pole != null)
        {
            _poleTargetScaleX = _pole.Scale.X;
            _pole.Visible = false;
        }
    }

    /// <summary>播完 1~4 段（血海 / 血柱 / 脚底粒子 / 巨影），结束时停在「血柱消失后」。</summary>
    public Task StartAsync() => _intro ??= PlayIntroAsync();

    /// <summary>巨影切成循环帧并在玩家位置起血雾，随后由调用方弹选牌界面。</summary>
    public async Task SummonAsync()
    {
        await StartAsync();

        SfxCmd.Play("event:/sfx/enemy/enemy_attacks/the_insatiable/the_insatiable_liquify_ground");
        if (_finalAttack != null && GodotObject.IsInstanceValid(_finalAttack))
            _finalAttack.Play(FinalAttackAnimLoop);

        _aura?.Start();
    }

    /// <summary>收牌后收尾：停粒子 → 巨影嘴部尖啸 + 震屏 → 巨影淡出 → 血海淡出 → 自删。</summary>
    public async Task FinishAsync()
    {
        await StartAsync();

        StopEmitters();
        //
        // if (_finalAttack != null && GodotObject.IsInstanceValid(_finalAttack))
        // {
        //     Vector2 screamPos = _finalAttack.GlobalPosition + ScreamLocalOffset * _finalAttack.Scale;
        //     VfxCmd.PlayVfx(screamPos, VfxCmd.screamVfx, NCombatRoom.Instance?.CombatVfxContainer);
        //     NGame.Instance?.ScreenShake(ShakeStrength.Strong, ShakeDuration.Short);
        // }
        await Cmd.Wait(0.25f);
        await FadeOutFinalAttackAsync();
        await FadeOutFloodAsync();
        this.QueueFreeSafely();
    }

    /// <summary>预览用收尾：停粒子 + 巨影/血海淡出，不播尖啸、不震屏、不销毁自身。</summary>
    public async Task FadeOutAsync()
    {
        await StartAsync();

        StopEmitters();
        await FadeOutFinalAttackAsync();
        await FadeOutFloodAsync();
    }

    /// <summary>只停粒子生成（尤魔用），血柱按自身时间轴播完后整体自删。</summary>
    public void StopParticles()
    {
        _particlesStopped = true;
        StopEmitters();
        _flood?.Stop();
        TryCleanUp();
    }

    private void StopEmitters()
    {
        _ground?.Stop();
        _aura?.Stop();
        _bubbleBack?.Stop();
        _bubbleFront?.Stop();
        if (_boilingFront != null && GodotObject.IsInstanceValid(_boilingFront))
            _boilingFront.Emitting = false;
    }

    private async Task FadeOutFinalAttackAsync()
    {
        if (_finalAttack == null || !GodotObject.IsInstanceValid(_finalAttack))
            return;

        Tween tween = CreateTween();
        tween.TweenProperty(_finalAttack, "modulate:a", 0f, FadeOutDuration);
        if (await tween.AwaitFinished(this) == TweenOutcome.Finished)
            _finalAttack.Visible = false;
    }

    private async Task FadeOutFloodAsync()
    {
        if (_flood == null || !GodotObject.IsInstanceValid(_flood))
            return;

        _flood.Stop();
        Tween tween = CreateTween();
        tween.TweenProperty(_flood, "modulate:a", 0f, FloodFadeDuration);
        await tween.AwaitFinished(this);
    }

    private async Task PlayIntroAsync()
    {
        EnsureFrontRoot();

        _flood?.Start();
        _ground?.Start();
        _bubbleBack?.Start();
        _bubbleFront?.Start();
        if (_boilingFront != null && GodotObject.IsInstanceValid(_boilingFront))
            _boilingFront.Emitting = true;

        await Cmd.Wait(PoleDelay);

        if (_pole != null)
        {
            _pole.Visible = true;
            _pole.Play();
            _pole.Scale = new Vector2(0f, _pole.Scale.Y);
            if (await TweenPoleWidthAsync(_poleTargetScaleX, PoleGrowDuration) != TweenOutcome.Finished)
                return;
        }

        // 血柱拉满的瞬间，柱后巨影出现，被血柱挡住
        if (PlayFinalAttack && _finalAttack != null)
        {
            _finalAttack.Visible = true;
            _finalAttack.Play(FinalAttackAnimIntro);
        }

        await WaitFastSlowAsync(PoleHoldFast, PoleHoldStandard);

        if (_pole != null)
        {
            if (await TweenPoleWidthAsync(0f, PoleShrinkDuration) != TweenOutcome.Finished)
                return;
            _pole.Visible = false;
        }

        await Cmd.Wait(AuraDelay);

        _introFinished = true;
        TryCleanUp();
    }

    /// <summary>快速模式走短时长；战斗外（编辑器预览）没有设置系统，直接用标准时长。</summary>
    private static async Task WaitFastSlowAsync(float fastSeconds, float standardSeconds)
    {
        if (NGame.Instance == null)
            await Cmd.Wait(standardSeconds);
        else
            await Cmd.CustomScaledWait(fastSeconds, standardSeconds);
    }

    private async Task<TweenOutcome> TweenPoleWidthAsync(float target, float duration)
    {
        if (_pole == null)
            return TweenOutcome.Finished;

        Tween tween = CreateTween();
        tween.TweenProperty(_pole, "scale:x", target, duration)
            .SetEase(Tween.EaseType.Out)
            .SetTrans(Tween.TransitionType.Quad);
        return await tween.AwaitFinished(this);
    }

    private void TryCleanUp()
    {
        if (_particlesStopped && _introFinished && GodotObject.IsInstanceValid(this))
            this.QueueFreeSafely();
    }

    private T? AddChildScene<T>(string path, Node parent, Vector2? localPosition = null) where T : Node
    {
        if (!ResourceLoader.Exists(path))
            return null;

        if (PreloadManager.Cache.GetScene(path).Instantiate<T>(PackedScene.GenEditState.Disabled) is not { } node)
            return null;

        if (localPosition.HasValue && node is Node2D node2D)
            node2D.Position = localPosition.Value;

        // 直接 AddChild：CallDeferred 会推迟到帧末，子场景 _Ready 拿不到发射器
        parent.AddChild(node);
        return node;
    }
}
