using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.TestSupport;
using TouhouAncients.Scripts.powers;

namespace TouhouAncients.Scripts.Vfx;

/// <summary>
/// 天罚石柱的要石战斗特效节点：挂在玩家 NCreature 下，负责浮空、下坠插地与腾空震荡波演出。
/// </summary>
public partial class NKeystoneFloatingCannonVfx : Node2D
{
    public const string ScenePath = "res://images/sprite/tenshi/tenshi_keystone.tscn";

    private const string NodeName = "TouhouTenshiKeystoneVfx";
    private const string NumberFontPath = "res://themes/kreon_bold_glyph_space_one.tres";

    private const string AnimFloatIdle = "float_idle";
    private const string AnimGroundIdle = "ground_idle";
    private const string AnimFall = "fall";
    private const string AnimRise = "rise";

    // 相对玩家 Hitbox 右缘/上缘的锚点偏移；根节点位于要石底端以便直接对齐脚底与地面特效
    private const float HorizontalOffset = 52f;
    private const float FloatTopOffset = 45f;
    private const float GroundTopOffset = 25f;
    private const float FallDuration = 0.20f;
    private const float RiseDuration = 0.24f;
    private const float BobAmplitude = 5f;
    private const float BobSpeed = 2.8f;

    private NCreature? _ownerNode;
    private Creature? _ownerCreature;
    private AnimatedSprite2D? _sprite;
    private Control? _hitbox;
    private Label? _damageLabel;
    private Vector2 _spriteBasePos;
    private Tween? _moveTween;
    private bool _inserted;
    private bool _isTransitioning;
    private bool _isHovered;
    private float _bobTime;

    /// <summary>确保要石特效已挂到目标玩家节点上并返回实例。</summary>
    public static NKeystoneFloatingCannonVfx? EnsureAttached(Creature creature, bool inserted = false)
    {
        if (TestMode.IsOn)
            return null;

        NCreature? creatureNode = NCombatRoom.Instance?.GetCreatureNode(creature);
        if (creatureNode == null || !GodotObject.IsInstanceValid(creatureNode))
            return null;

        if (creatureNode.GetNodeOrNull<NKeystoneFloatingCannonVfx>(NodeName) is { } existing)
            return existing;

        NKeystoneFloatingCannonVfx vfx = PreloadManager.Cache.GetScene(ScenePath)
            .Instantiate<NKeystoneFloatingCannonVfx>(PackedScene.GenEditState.Disabled);
        vfx.Name = NodeName;
        vfx._ownerNode = creatureNode;
        vfx._inserted = inserted;
        creatureNode.AddChildSafely(vfx);
        return vfx;
    }

    /// <summary>从目标玩家节点移除要石特效。</summary>
    public static void Detach(Creature creature)
    {
        if (TestMode.IsOn)
            return;

        NCreature? creatureNode = NCombatRoom.Instance?.GetCreatureNode(creature);
        if (creatureNode?.GetNodeOrNull<NKeystoneFloatingCannonVfx>(NodeName) is not { } existing)
            return;

        existing.GetParent()?.RemoveChild(existing);
        existing.QueueFreeSafely();
    }

    public override void _Ready()
    {
        _sprite = GetNodeOrNull<AnimatedSprite2D>("Sprite");
        _hitbox = GetNodeOrNull<Control>("Hitbox");
        _damageLabel = GetNodeOrNull<Label>("DamageLabel");
        if (_sprite != null)
        {
            _spriteBasePos = _sprite.Position;
        }

        if (_damageLabel != null && ResourceLoader.Exists(NumberFontPath))
        {
            if (ResourceLoader.Load<Font>(NumberFontPath) is { } font)
            {
                _damageLabel.AddThemeFontOverride("font", font);
            }
        }

        if (_hitbox != null)
        {
            _hitbox.MouseEntered += OnMouseEntered;
            _hitbox.MouseExited += OnMouseExited;
        }

        _ownerCreature = _ownerNode?.Entity;
        if (_ownerCreature != null)
        {
            _ownerCreature.PowerApplied += OnPowerChanged;
            _ownerCreature.PowerIncreased += OnPowerIncreased;
            _ownerCreature.PowerDecreased += OnPowerDecreased;
            _ownerCreature.PowerRemoved += OnPowerChanged;
        }

        Position = _inserted ? GetGroundLocalPosition() : GetFloatLocalPosition();
        PlayAnim(_inserted ? AnimGroundIdle : AnimFloatIdle);
        RefreshDamageDisplay();
        NKeystoneSeismicWaveVfx.Warmup();
        CombatManager.Instance.CombatEnded += OnCombatEnded;
    }

    public override void _ExitTree()
    {
        CombatManager.Instance.CombatEnded -= OnCombatEnded;
        if (_ownerCreature != null)
        {
            _ownerCreature.PowerApplied -= OnPowerChanged;
            _ownerCreature.PowerIncreased -= OnPowerIncreased;
            _ownerCreature.PowerDecreased -= OnPowerDecreased;
            _ownerCreature.PowerRemoved -= OnPowerChanged;
            _ownerCreature = null;
        }

        HideHoverTip();
        _moveTween?.Kill();
        _moveTween = null;
    }

    public override void _Process(double delta)
    {
        if (_ownerNode == null || !GodotObject.IsInstanceValid(_ownerNode))
            return;

        if (!_isTransitioning)
        {
            Position = _inserted ? GetGroundLocalPosition() : GetFloatLocalPosition();
        }

        if (_sprite == null)
            return;

        if (!_inserted && !_isTransitioning)
        {
            _bobTime += (float)delta;
            _sprite.Position = _spriteBasePos + new Vector2(0f, Mathf.Sin(_bobTime * BobSpeed) * BobAmplitude);
        }
        else
        {
            _sprite.Position = _spriteBasePos;
        }
    }

    /// <summary>播放下坠插地动画，落地后切为落地呼吸帧并在要石位置播扬尘特效。</summary>
    public async Task PlayInsertAsync()
    {
        if (!IsInsideTree() || _ownerNode == null || !GodotObject.IsInstanceValid(_ownerNode))
            return;

        _moveTween?.Kill();
        _inserted = true;
        _isTransitioning = true;
        PlayAnim(AnimFall);

        Vector2 targetPos = GetGroundLocalPosition();
        Tween tween = CreateTween();
        _moveTween = tween;
        tween.TweenProperty(this, "position", targetPos, FallDuration)
            .SetEase(Tween.EaseType.In)
            .SetTrans(Tween.TransitionType.Quad);

        TweenOutcome outcome = await tween.AwaitFinished(this);
        if (outcome != TweenOutcome.Finished || !IsInsideTree() || _moveTween != tween)
            return;

        _moveTween = null;
        _isTransitioning = false;
        Position = GetGroundLocalPosition();
        PlayAnim(AnimGroundIdle);
        VfxCmd.PlayVfx(GlobalPosition, VfxCmd.sandyImpactPath, _ownerNode.Entity.GetVfxContainer());
    }

    /// <summary>在要石地面位置触发轻微震屏与震荡波，并令要石腾空返回右上方浮空位置。</summary>
    public void PlayPullOut()
    {
        if (!IsInsideTree() || _ownerNode == null || !GodotObject.IsInstanceValid(_ownerNode))
            return;

        // 先取地面坐标再起飞，避免震荡波偏到半空
        Vector2 burstPos = GlobalPosition;
        NGame.Instance?.ScreenShake(ShakeStrength.Weak, ShakeDuration.Short);
        SpawnShockwave(burstPos);

        _moveTween?.Kill();
        _inserted = false;
        _isTransitioning = true;
        _bobTime = 0f;

        TaskHelper.RunSafely(RiseToFloatAsync());
    }

    private async Task RiseToFloatAsync()
    {
        await Cmd.Wait(0.05f);
        PlayAnim(AnimRise);
        VfxCmd.PlayVfx(GlobalPosition, VfxCmd.sandyImpactPath, _ownerNode.Entity.GetVfxContainer());
        Vector2 targetPos = GetFloatLocalPosition();
        Tween tween = CreateTween();
        _moveTween = tween;
        tween.TweenProperty(this, "position", targetPos, RiseDuration)
            .SetEase(Tween.EaseType.Out)
            .SetTrans(Tween.TransitionType.Quad);

        TweenOutcome outcome = await tween.AwaitFinished(this);
        if (outcome != TweenOutcome.Finished || !IsInsideTree() || _moveTween != tween)
            return;

        _moveTween = null;
        _isTransitioning = false;
        Position = GetFloatLocalPosition();
        PlayAnim(AnimFloatIdle);
    }

    private Vector2 GetFloatLocalPosition()
    {
        if (_ownerNode?.Hitbox is { } hitbox && GodotObject.IsInstanceValid(hitbox))
        {
            return new Vector2(
                hitbox.Position.X + hitbox.Size.X + HorizontalOffset,
                hitbox.Position.Y + FloatTopOffset);
        }

        return new Vector2(170f, -215f);
    }

    private Vector2 GetGroundLocalPosition()
    {
        if (_ownerNode?.Hitbox is { } hitbox && GodotObject.IsInstanceValid(hitbox))
        {
            return new Vector2(
                hitbox.Position.X + hitbox.Size.X + HorizontalOffset,
                hitbox.Position.Y + hitbox.Size.Y + GroundTopOffset);
        }

        return new Vector2(170f, 25f);
    }

    private void PlayAnim(string animName)
    {
        if (_sprite == null || !GodotObject.IsInstanceValid(_sprite))
            return;

        _sprite.Play(animName);
    }

    private void SpawnShockwave(Vector2 globalPos)
    {
        if (TestMode.IsOn)
            return;

        // 挂到 BackCombatVfxContainer 铺在地面背景与角色之间，使地震波从所有人脚下扫过
        Control? container = NCombatRoom.Instance?.BackCombatVfxContainer
            ?? NCombatRoom.Instance?.CombatVfxContainer;
        if (container == null || !GodotObject.IsInstanceValid(container))
            return;

        NKeystoneSeismicWaveVfx? vfx = NKeystoneSeismicWaveVfx.Create(globalPos);
        if (vfx == null)
            return;

        container.AddChildSafely(vfx);
        vfx.GlobalPosition = globalPos;
    }

    private void OnPowerChanged(PowerModel power)
    {
        if (power is KeystonePower)
        {
            RefreshDamageDisplay();
        }
    }

    private void OnPowerIncreased(PowerModel power, int _, bool __)
    {
        if (power is KeystonePower)
        {
            RefreshDamageDisplay();
        }
    }

    private void OnPowerDecreased(PowerModel power, bool _)
    {
        if (power is KeystonePower)
        {
            RefreshDamageDisplay();
        }
    }

    private void RefreshDamageDisplay()
    {
        if (_damageLabel == null || !GodotObject.IsInstanceValid(_damageLabel))
            return;

        KeystonePower? power = _ownerCreature?.GetPower<KeystonePower>();
        if (power != null)
        {
            _damageLabel.Text = power.Amount.ToString();
            _damageLabel.Visible = true;
        }
        else
        {
            _damageLabel.Text = string.Empty;
            _damageLabel.Visible = false;
        }

        if (_isHovered)
        {
            ShowHoverTip();
        }
    }

    private void OnMouseEntered()
    {
        _isHovered = true;
        ShowHoverTip();
    }

    private void OnMouseExited()
    {
        _isHovered = false;
        HideHoverTip();
    }

    private void ShowHoverTip()
    {
        if (_hitbox == null || !GodotObject.IsInstanceValid(_hitbox))
            return;

        KeystonePower? power = _ownerCreature?.GetPower<KeystonePower>();
        HoverTip tip = power != null ? power.CreateHoverTip() : ModelDb.Power<KeystonePower>().DumbHoverTip;
        NHoverTipSet.Remove(_hitbox);
        NHoverTipSet.CreateAndShow(_hitbox, tip, HoverTip.GetHoverTipAlignment(_hitbox))?.SetFollowOwner();
    }

    private void HideHoverTip()
    {
        if (_hitbox == null || !GodotObject.IsInstanceValid(_hitbox))
            return;

        NHoverTipSet.Remove(_hitbox);
    }

    private void OnCombatEnded(CombatRoom _) => this.QueueFreeSafely();
}
