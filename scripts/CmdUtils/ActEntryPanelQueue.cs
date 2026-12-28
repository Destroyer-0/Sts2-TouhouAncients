using System;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace TouhouAncients.Scripts.CmdUtils;

/// <summary>进幕弹窗的排队闸门，负责串行展示、压住地图与锁定进幕期间的地图移动。</summary>
internal static class ActEntryPanelQueue
{
    private static SemaphoreSlim _gate = new(1, 1);

    // 复用同一个 Callable，否则 Disconnect 会因实例不同而失配
    private static readonly Callable MapGuard = Callable.From(CloseMap);

    private static int _generation;
    private static int _actEntryDepth;
    private static int _pending;
    private static bool _mapHeld;
    private static IRunState? _heldRunState;
    private static bool _desiredTravelEnabled;
    private static bool _suppressTravelIntercept;

    private static bool IsBlockingTravel => _actEntryDepth > 0 || _pending > 0;

    internal static int BeginActEntry()
    {
        _actEntryDepth++;
        return _generation;
    }

    internal static Task TrackActEntry(Task? original, int generation)
    {
        if (original == null)
        {
            EndActEntry(generation);
            return Task.CompletedTask;
        }

        return AwaitActEntry(original, generation);
    }

    private static async Task AwaitActEntry(Task original, int generation)
    {
        try
        {
            await original;
        }
        finally
        {
            EndActEntry(generation);
        }
    }

    // 拦截进幕与弹窗期间的 SetTravelEnabled，记下期望状态留待收尾恢复
    internal static void FilterSetTravelEnabled(ref bool enabled)
    {
        if (!IsBlockingTravel || _suppressTravelIntercept) return;

        _desiredTravelEnabled = enabled;
        enabled = false;
    }

    internal static void Reset()
    {
        NMapScreen? mapScreen = NMapScreen.Instance;
        if (mapScreen != null && GodotObject.IsInstanceValid(mapScreen)
            && mapScreen.IsConnected(NMapScreen.SignalName.Opened, MapGuard))
        {
            mapScreen.Disconnect(NMapScreen.SignalName.Opened, MapGuard);
        }

        _generation++;
        _actEntryDepth = 0;
        _pending = 0;
        _mapHeld = false;
        _heldRunState = null;
        _desiredTravelEnabled = false;
        _suppressTravelIntercept = false;
        _gate = new SemaphoreSlim(1, 1);
    }

    public static async Task Run(Player player, Func<Task> show)
    {
        int gen = _generation;
        SemaphoreSlim gate = _gate;
        Interlocked.Increment(ref _pending);
        await gate.WaitAsync();
        try
        {
            if (gen != _generation) return;
            HoldMap(player);
            await show();
        }
        finally
        {
            gate.Release();
            if (gen == _generation)
            {
                Interlocked.Decrement(ref _pending);
                ReleaseIfIdle();
            }
        }
    }

    private static void EndActEntry(int generation)
    {
        if (generation != _generation) return;
        if (_actEntryDepth > 0) _actEntryDepth--;
        ReleaseIfIdle();
    }

    private static void ReleaseIfIdle()
    {
        if (_actEntryDepth > 0 || _pending > 0) return;

        ReleaseMap();
        RestoreTravelIfNeeded();
    }

    // 地图盖在 overlay 之上，仅本机玩家且处于 MapRoom 或地图已打开时压住它
    private static void HoldMap(Player player)
    {
        if (_mapHeld) return;

        NMapScreen? mapScreen = NMapScreen.Instance;
        if (mapScreen == null || !GodotObject.IsInstanceValid(mapScreen) || !LocalContext.IsMe(player)) return;

        bool inMapRoom = player.RunState.CurrentRoom is MapRoom;
        if (!mapScreen.IsOpen && !inMapRoom) return;

        if (mapScreen.IsTravelEnabled)
        {
            _desiredTravelEnabled = true;
            _suppressTravelIntercept = true;
            try
            {
                mapScreen.SetTravelEnabled(false);
            }
            finally
            {
                _suppressTravelIntercept = false;
            }
        }

        if (mapScreen.IsOpen) mapScreen.Close(animateOut: false);

        if (!mapScreen.IsConnected(NMapScreen.SignalName.Opened, MapGuard))
        {
            mapScreen.Connect(NMapScreen.SignalName.Opened, MapGuard);
        }

        _mapHeld = true;
        _heldRunState = player.RunState;
    }

    private static void ReleaseMap()
    {
        if (!_mapHeld) return;
        _mapHeld = false;

        IRunState? runState = _heldRunState;
        _heldRunState = null;

        NMapScreen? mapScreen = NMapScreen.Instance;
        if (mapScreen == null || !GodotObject.IsInstanceValid(mapScreen)) return;

        if (mapScreen.IsConnected(NMapScreen.SignalName.Opened, MapGuard))
        {
            mapScreen.Disconnect(NMapScreen.SignalName.Opened, MapGuard);
        }

        if (runState?.CurrentRoom is MapRoom) mapScreen.Open();
    }

    private static void RestoreTravelIfNeeded()
    {
        if (!_desiredTravelEnabled) return;
        _desiredTravelEnabled = false;

        NMapScreen? mapScreen = NMapScreen.Instance;
        if (mapScreen == null || !GodotObject.IsInstanceValid(mapScreen) || mapScreen.IsTraveling) return;

        mapScreen.SetTravelEnabled(true);
    }

    private static void CloseMap() => NMapScreen.Instance?.Close(animateOut: false);
}
