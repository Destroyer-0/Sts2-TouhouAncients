using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Runs;

namespace TouhouAncients.Scripts.relics;

/// <summary>
/// 溪谷地图：怪物-问号-问号/怪物-怪物/问号-问号/怪物-火堆-宝箱-精英/怪物-怪物/问号-火堆-精英-商店-商店-火堆-Boss。
/// </summary>
public class ValleyMapAct : ActMap
{
    private static readonly MapPointType[][] Rows =
    [
        [MapPointType.Monster],
        [MapPointType.Unknown],
        [MapPointType.Unknown, MapPointType.Monster],
        [MapPointType.Monster, MapPointType.Unknown],
        [MapPointType.Unknown, MapPointType.Monster],
        [MapPointType.RestSite, MapPointType.Treasure],
        [MapPointType.Treasure, MapPointType.RestSite],
        [MapPointType.Elite, MapPointType.Monster],
        [MapPointType.Monster, MapPointType.Unknown],
        [MapPointType.RestSite],
        [MapPointType.Elite],
        [MapPointType.Shop],
        [MapPointType.Shop],
        [MapPointType.RestSite]
    ];

    public override MapPoint BossMapPoint { get; }
    public override MapPoint StartingMapPoint { get; }
    public override MapPoint? SecondBossMapPoint { get; }

    protected override MapPoint?[,] Grid { get; }

    public ValleyMapAct(IRunState runState)
    {
        Grid = new MapPoint[7, Rows.Length + 1];

        StartingMapPoint = new MapPoint(GetColumnCount() / 2, 0)
        {
            PointType = MapPointType.Ancient
        };
        BossMapPoint = new MapPoint(GetColumnCount() / 2, GetRowCount())
        {
            PointType = MapPointType.Boss
        };
        SecondBossMapPoint = runState is { AscensionLevel: >= (int)AscensionLevel.DoubleBoss, Act.Index: 2 }
            ? new MapPoint(GetColumnCount() / 2, GetRowCount() + 1) { PointType = MapPointType.Boss }
            : null;

        var rowNodes = new List<MapPoint>[Rows.Length];
        for (int r = 0; r < Rows.Length; r++)
        {
            var types = Rows[r];
            int rowIndex = r + 1;
            var nodes = new List<MapPoint>(types.Length);

            if (types.Length == 1)
            {
                var p = new MapPoint(3, rowIndex) { PointType = types[0] };
                Grid[3, rowIndex] = p;
                nodes.Add(p);
            }
            else
            {
                int[] cols = [2, 4];
                for (int c = 0; c < types.Length; c++)
                {
                    var p = new MapPoint(cols[c], rowIndex) { PointType = types[c] };
                    Grid[cols[c], rowIndex] = p;
                    nodes.Add(p);
                }
            }

            rowNodes[r] = nodes;
            if (r > 0)
            {
                foreach (var prev in rowNodes[r - 1])
                {
                    foreach (var cur in nodes)
                    {
                        prev.AddChildPoint(cur);
                    }
                }
            }
        }

        foreach (var first in rowNodes[0])
        {
            startMapPoints.Add(first);
            StartingMapPoint.AddChildPoint(first);
        }

        foreach (var last in rowNodes[^1])
        {
            last.AddChildPoint(BossMapPoint);
        }

        if (SecondBossMapPoint != null)
        {
            BossMapPoint.AddChildPoint(SecondBossMapPoint);
        }
    }
}
