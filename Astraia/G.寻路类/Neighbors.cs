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
public readonly record struct Neighbors(int x, int y, int cost)
{
    public static readonly Neighbors[] Indices;

    static Neighbors()
    {
        Indices = new Neighbors[8];

        Indices[0] = new Neighbors(+0, 1, 10);
        Indices[1] = new Neighbors(+1, 1, 14);
        Indices[2] = new Neighbors(-1, 1, 14);

        Indices[3] = new Neighbors(+0, -1, 10);
        Indices[4] = new Neighbors(+1, -1, 14);
        Indices[5] = new Neighbors(-1, -1, 14);

        Indices[6] = new Neighbors(+1, 0, 10);
        Indices[7] = new Neighbors(-1, 0, 10);
    }
}