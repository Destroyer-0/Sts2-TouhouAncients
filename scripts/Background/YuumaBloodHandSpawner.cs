using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Saves;

namespace TouhouAncients.Scripts.Background;

/// <summary>
/// 在饕餮尤魔释放 GreedMove 后，于血池远/中/近三层随机生成血手序列帧动画。
/// 血手不仅在各层内 Y-Sort，也会与玩家脚底 Y 坐标比较：
/// 位于玩家脚底上方（更远）的血手在玩家背后，位于玩家脚底下方（更近）的血手在玩家前方（低于 UI）。
/// </summary>
public partial class YuumaBloodHandSpawner : Node
{
    [Export] public bool Active { get; set; } = false;
    [Export] public bool YSortWithCreatures { get; set; } = true;
    [Export] public float CreatureFootYOffset { get; set; } = 0f;
    [Export] public Vector2 SpawnXRange { get; set; } = new(-280f, 280f);

    [ExportGroup("Far (远景)")]
    [Export] public SpriteFrames? FarFrames { get; set; }
    [Export] public NodePath FarContainerPath { get; set; } = "../Layers/HandsFar";
    [Export] public Vector2 FarYRange { get; set; } = new(-190f, -168f);
    [Export] public Vector2 FarIntervalRange { get; set; } = new(0.9f, 2.0f);
    [Export] public int FarMaxActive { get; set; } = 4;

    [ExportGroup("Mid (中景)")]
    [Export] public SpriteFrames? MidFrames { get; set; }
    [Export] public NodePath MidContainerPath { get; set; } = "../Layers/HandsMid";
    [Export] public Vector2 MidYRange { get; set; } = new(-152f, -116f);
    [Export] public Vector2 MidIntervalRange { get; set; } = new(1.2f, 2.6f);
    [Export] public int MidMaxActive { get; set; } = 3;

    [ExportGroup("Near (近景)")]
    [Export] public SpriteFrames? NearFrames { get; set; }
    [Export] public NodePath NearAnchorPath { get; set; } = "../Layers/HandsNearFallback";
    [Export] public Vector2 NearYRange { get; set; } = new(-92f, -48f);
    [Export] public Vector2 NearIntervalRange { get; set; } = new(1.8f, 3.6f);
    [Export] public int NearMaxActive { get; set; } = 2;

    private readonly RandomNumberGenerator _rng = new();
    private readonly List<AnimatedSprite2D> _activeFar = new();
    private readonly List<AnimatedSprite2D> _activeMid = new();
    private readonly List<AnimatedSprite2D> _activeNear = new();

    private Control? _farContainer;
    private Control? _midContainer;
    private Control? _nearAnchor;
    private Node2D? _combatFrontRoot;
    private Node2D? _combatBackRoot;
    private IReadOnlyList<Creature>? _creatures;
    private Callable _phobiaCallable;
    private bool _phobiaSuppressed;

    private double _farTimer;
    private double _midTimer;
    private double _nearTimer;

    public override void _EnterTree()
    {
        _phobiaCallable = Callable.From(UpdatePhobiaMode);
        if (NGame.Instance != null && !NGame.Instance.IsConnected(NGame.SignalName.PhobiaModeToggled, _phobiaCallable))
        {
            NGame.Instance.Connect(NGame.SignalName.PhobiaModeToggled, _phobiaCallable);
        }
    }

    public override void _Ready()
    {
        _rng.Randomize();
        _farContainer = ResolveControl(FarContainerPath, "HandsFar");
        _midContainer = ResolveControl(MidContainerPath, "HandsMid");
        _nearAnchor = ResolveControl(NearAnchorPath, "HandsNearFallback");

        if (_farContainer != null) _farContainer.YSortEnabled = true;
        if (_midContainer != null) _midContainer.YSortEnabled = true;
        if (_nearAnchor != null) _nearAnchor.YSortEnabled = true;

        UpdatePhobiaMode();
    }

    public override void _ExitTree()
    {
        if (NGame.Instance != null && NGame.Instance.IsConnected(NGame.SignalName.PhobiaModeToggled, _phobiaCallable))
        {
            NGame.Instance.Disconnect(NGame.SignalName.PhobiaModeToggled, _phobiaCallable);
        }

        // 清理挂载在外部战斗 VFX 容器中的 Y-Sort 节点，避免切场景残留
        ClearList(_activeFar);
        ClearList(_activeMid);
        ClearList(_activeNear);
        FreeExternalRoot(ref _combatFrontRoot);
        FreeExternalRoot(ref _combatBackRoot);
    }

    public override void _Process(double delta)
    {
        if (!Active || _phobiaSuppressed)
        {
            return;
        }

        TickLayer(delta, ref _farTimer, FarIntervalRange, FarMaxActive, _activeFar, FarFrames, SpawnFar);
        TickLayer(delta, ref _midTimer, MidIntervalRange, MidMaxActive, _activeMid, MidFrames, SpawnMid);
        TickLayer(delta, ref _nearTimer, NearIntervalRange, NearMaxActive, _activeNear, NearFrames, SpawnNear);
    }

    private void UpdatePhobiaMode()
    {
        _phobiaSuppressed = IsPhobiaModeEnabled();
        if (_phobiaSuppressed)
        {
            ClearList(_activeFar);
            ClearList(_activeMid);
            ClearList(_activeNear);
        }
    }

    private static bool IsPhobiaModeEnabled()
    {
        // 独立预览场景无 SaveManager 时默认为未开启
        if (NGame.Instance == null)
        {
            return false;
        }

        return SaveManager.Instance?.PrefsSave?.PhobiaMode == true;
    }

    /// <summary>开始持续生成血手动画（由 GreedMove 调用），并立刻错峰冒出一批开场血手。</summary>
    public void StartSpawning(IReadOnlyList<Creature>? creatures = null)
    {
        if (creatures != null)
        {
            _creatures = creatures;
        }

        if (Active)
        {
            return;
        }

        Active = true;
        _farTimer = 0.05;
        _midTimer = 0.22;
        _nearTimer = 0.40;
    }

    /// <summary>停止生成血手动画（用于调试预览切换）。</summary>
    public void StopSpawning(bool clearExisting = false)
    {
        Active = false;
        if (clearExisting)
        {
            ClearList(_activeFar);
            ClearList(_activeMid);
            ClearList(_activeNear);
        }
    }

    private void TickLayer(
        double delta,
        ref double timer,
        Vector2 intervalRange,
        int maxActive,
        List<AnimatedSprite2D> activeList,
        SpriteFrames? frames,
        System.Action<SpriteFrames, string> spawner)
    {
        if (frames == null)
        {
            return;
        }

        timer -= delta;
        if (timer > 0.0)
        {
            return;
        }

        PruneDead(activeList);
        if (activeList.Count < maxActive && PickAnimation(frames) is { } animName)
        {
            spawner(frames, animName);
        }

        float min = Mathf.Max(0.15f, Mathf.Min(intervalRange.X, intervalRange.Y));
        float max = Mathf.Max(min, Mathf.Max(intervalRange.X, intervalRange.Y));
        timer = _rng.RandfRange(min, max);
    }

    private string? PickAnimation(SpriteFrames frames)
    {
        string[] names = frames.GetAnimationNames();
        if (names.Length == 0)
        {
            return null;
        }

        int start = _rng.RandiRange(0, names.Length - 1);
        for (int i = 0; i < names.Length; i++)
        {
            string name = names[(start + i) % names.Length];
            if (frames.GetFrameCount(name) > 0)
            {
                return name;
            }
        }

        return null;
    }

    private void SpawnFar(SpriteFrames frames, string animName) =>
        SpawnLayered(frames, animName, _farContainer, FarYRange, _activeFar, defaultInFront: false, useBackVfxWhenBehind: false);

    private void SpawnMid(SpriteFrames frames, string animName) =>
        SpawnLayered(frames, animName, _midContainer, MidYRange, _activeMid, defaultInFront: false, useBackVfxWhenBehind: false);

    private void SpawnNear(SpriteFrames frames, string animName) =>
        SpawnLayered(frames, animName, _nearAnchor, NearYRange, _activeNear, defaultInFront: true, useBackVfxWhenBehind: true);

    private void SpawnLayered(
        SpriteFrames frames,
        string animName,
        Control? localAnchor,
        Vector2 yRange,
        List<AnimatedSprite2D> activeList,
        bool defaultInFront,
        bool useBackVfxWhenBehind)
    {
        if (localAnchor == null)
        {
            return;
        }

        Vector2 localPos = RandomPoint(yRange);
        AnimatedSprite2D sprite = CreateHandSprite(frames, animName);

        NCombatRoom? combatRoom = NCombatRoom.Instance;
        if (combatRoom != null)
        {
            Transform2D anchorXform = localAnchor.GetGlobalTransform();
            Vector2 worldPos = anchorXform * localPos;
            bool inFront = ShouldRenderInFrontOfCreatures(combatRoom, worldPos, defaultInFront);

            if (inFront && combatRoom.CombatVfxContainer != null)
            {
                Node2D frontRoot = EnsureExternalRoot(ref _combatFrontRoot, combatRoom.CombatVfxContainer, "YuumaFrontHandsYSort");
                frontRoot.AddChild(sprite);
                sprite.GlobalPosition = worldPos;
                sprite.GlobalScale = anchorXform.Scale;
            }
            else if (useBackVfxWhenBehind && combatRoom.BackCombatVfxContainer != null)
            {
                Node2D backRoot = EnsureExternalRoot(ref _combatBackRoot, combatRoom.BackCombatVfxContainer, "YuumaBackHandsYSort");
                backRoot.AddChild(sprite);
                sprite.GlobalPosition = worldPos;
                sprite.GlobalScale = anchorXform.Scale;
            }
            else
            {
                sprite.Position = localPos;
                localAnchor.AddChild(sprite);
            }
        }
        else
        {
            sprite.Position = localPos;
            localAnchor.AddChild(sprite);
        }

        TrackSprite(sprite, activeList);
    }

    private bool ShouldRenderInFrontOfCreatures(NCombatRoom combatRoom, Vector2 worldPos, bool defaultInFront)
    {
        if (!YSortWithCreatures || _creatures == null || _creatures.Count == 0)
        {
            return defaultInFront;
        }

        // 用 Hitbox 底部 Y（脚底世界坐标）与水平距离最近的角色（玩家 + Boss/敌人）做 Y-Sort
        float nearestFootY = 0f;
        float bestDx = float.MaxValue;
        bool found = false;

        foreach (Creature creature in _creatures)
        {
            NCreature? node = combatRoom.GetCreatureNode(creature);
            if (node == null || !IsInstanceValid(node))
            {
                continue;
            }

            Rect2 hitboxRect = node.Hitbox.GetGlobalRect();
            float centerX = hitboxRect.GetCenter().X;
            float footY = hitboxRect.End.Y;

            float dx = Mathf.Abs(centerX - worldPos.X);
            if (dx < bestDx)
            {
                bestDx = dx;
                nearestFootY = footY;
                found = true;
            }
        }

        if (!found)
        {
            return defaultInFront;
        }

        return worldPos.Y > nearestFootY + CreatureFootYOffset;
    }

    private static Node2D EnsureExternalRoot(ref Node2D? root, Control container, string name)
    {
        if (!IsInstanceValid(root))
        {
            root = new Node2D
            {
                Name = name,
                YSortEnabled = true,
            };
            container.AddChild(root);
        }

        return root!;
    }

    private static void FreeExternalRoot(ref Node2D? root)
    {
        if (IsInstanceValid(root))
        {
            root!.QueueFree();
        }
        root = null;
    }

    private AnimatedSprite2D CreateHandSprite(SpriteFrames frames, string animName)
    {
        Texture2D? firstFrame = frames.GetFrameTexture(animName, 0);
        Vector2 size = firstFrame?.GetSize() ?? Vector2.Zero;

        var sprite = new AnimatedSprite2D
        {
            SpriteFrames = frames,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Centered = false,
            Offset = new Vector2(-size.X * 0.5f, -size.Y),
            FlipH = _rng.Randf() < 0.5f,
        };
        sprite.Play(animName);
        return sprite;
    }

    private void TrackSprite(AnimatedSprite2D sprite, List<AnimatedSprite2D> list)
    {
        list.Add(sprite);
        sprite.AnimationFinished += () =>
        {
            list.Remove(sprite);
            if (IsInstanceValid(sprite))
            {
                sprite.QueueFree();
            }
        };
    }

    private Vector2 RandomPoint(Vector2 yRange)
    {
        float x = _rng.RandfRange(Mathf.Min(SpawnXRange.X, SpawnXRange.Y), Mathf.Max(SpawnXRange.X, SpawnXRange.Y));
        float y = _rng.RandfRange(Mathf.Min(yRange.X, yRange.Y), Mathf.Max(yRange.X, yRange.Y));
        return new Vector2(x, y);
    }

    private Control? ResolveControl(NodePath path, string fallbackName)
    {
        Control? node = !path.IsEmpty ? GetNodeOrNull<Control>(path) : null;
        return node ?? GetParent()?.FindChild(fallbackName, true, false) as Control;
    }

    private static void PruneDead(List<AnimatedSprite2D> list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (!IsInstanceValid(list[i]))
            {
                list.RemoveAt(i);
            }
        }
    }

    private static void ClearList(List<AnimatedSprite2D> list)
    {
        foreach (AnimatedSprite2D sprite in list)
        {
            if (IsInstanceValid(sprite))
            {
                sprite.QueueFree();
            }
        }
        list.Clear();
    }
}
