// *********************************************************************************
// # Project: Astraia
// # Unity: 6000.3.5f1
// # Author: 云谷千羽
// # Version: 1.0.0
// # History: 2026-08-14 20:08:13
// # Recently: 2026-09-06 15:30:40
// # Copyright: 2024, 云谷千羽
// # Description: This is an automatically generated comment.
// *********************************************************************************

namespace Astraia;

[Serializable]
public sealed class AStar : Pathfinding
{
    private PriorityQueue opened;

    private int[] parent;
    private int[] gScore;
    private int[] fScore;
    private bool[] closed;

    private readonly List<int> indices = new();
    private readonly List<Position> copied = new();

    public AStar(int width, int height, int[] costs) : base(width, height, costs)
    {
        parent = new int[width * height];
        gScore = new int[width * height];
        fScore = new int[width * height];
        closed = new bool[width * height];

        Array.Fill(parent, -1);
        Array.Fill(gScore, INF);
        Array.Fill(fScore, INF);
        opened = new PriorityQueue(fScore);
    }

    public IList<Position> Rebuild(int sx, int sy, int ex, int ey)
    {
        foreach (var i in indices)
        {
            parent[i] = -1;
            gScore[i] = INF;
            fScore[i] = INF;
            closed[i] = false;
        }

        indices.Clear();

        var s = Index(sx, sy);
        var e = Index(ex, ey);
        indices.Add(s);

        gScore[s] = 0;
        fScore[s] = Heuristic(s, e);

        opened.Clear();
        opened.Enqueue(s);

        while (opened.Count > 0)
        {
            var i = opened.Dequeue();

            if (closed[i])
            {
                continue;
            }

            closed[i] = true;

            if (i == e)
            {
                return Reconstruct(e);
            }

            var cx = i % width;
            var cy = i / width;

            foreach (var n in Neighbors.Indices)
            {
                if (!CanMove(cx, cy, n))
                {
                    continue;
                }

                var nx = cx + n.x;
                var ny = cy + n.y;
                var j = Index(nx, ny);

                if (closed[j])
                {
                    continue;
                }

                var gCost = gScore[i] + n.cost * costs[j];
                if (gCost < gScore[j])
                {
                    if (gScore[j] == INF)
                    {
                        indices.Add(j);
                    }

                    parent[j] = i;
                    gScore[j] = gCost;
                    fScore[j] = gCost + Heuristic(j, e);
                    opened.Enqueue(j);
                }
            }
        }

        return Array.Empty<Position>();
    }

    private int Heuristic(int a, int b)
    {
        var sx = a % width;
        var sy = a / width;

        var ex = b % width;
        var ey = b / width;

        var nx = Math.Abs(sx - ex);
        var ny = Math.Abs(sy - ey);

        var min = Math.Min(nx, ny);
        var max = Math.Max(nx, ny);

        return 14 * min + 10 * (max - min);
    }

    private List<Position> Reconstruct(int e)
    {
        copied.Clear();
        while (e != -1)
        {
            copied.Add(new Position(e % width, e / width));
            e = parent[e];
        }

        copied.Reverse();
        return copied;
    }
}