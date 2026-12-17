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

public static class Seed
{
    private static Random random = new(unchecked((int)DateTime.Now.Ticks));

    public static int Next()
    {
        return random.Next();
    }

    public static int Next(int max)
    {
        return random.Next(max);
    }

    public static int Next(int min, int max)
    {
        return random.Next(min, max);
    }

    public static int Sign(int min, int max)
    {
        return random.Sign(min, max);
    }

    public static int Integer()
    {
        return random;
    }

    public static Fixation Next(Fixation max)
    {
        return random.Next(max);
    }

    public static Fixation Next(Fixation min, Fixation max)
    {
        return random.Next(min, max);
    }

    public static Fixation Sign(Fixation min, Fixation max)
    {
        return random.Sign(min, max);
    }

    public static Fixation Percent()
    {
        return random.Next(100f);
    }

    public static T Next<T>(IList<T> source)
    {
        return source[Next(0, source.Count)];
    }

    public static T Next<T>(IEnumerable<T> source)
    {
        var result = default(T);
        var count = 0;

        foreach (var item in source)
        {
            if (Next(0, ++count) == 0)
            {
                result = item;
            }
        }

        return result;
    }

    public static T Next<T>() where T : unmanaged, Enum
    {
        return Enum<T>.Values[random.Next(Enum<T>.Values.Length)];
    }

    public static T Next<T>(T maxValue) where T : unmanaged, Enum
    {
        return Enum<T>.Values[random.Next(maxValue.Index() + 1)];
    }

    public static T Next<T>(T minValue, T maxValue) where T : unmanaged, Enum
    {
        return Enum<T>.Values[random.Next(minValue.Index(), maxValue.Index() + 1)];
    }

    public static T[] Array<T>() where T : unmanaged, Enum
    {
        return Enum<T>.Values;
    }

    public static int Count<T>() where T : unmanaged, Enum
    {
        return Enum<T>.Values.Length;
    }

    public static int Index<T>(this T value) where T : unmanaged, Enum
    {
        return Enum<T>.Indices[value];
    }

    private static class Enum<T> where T : unmanaged, Enum
    {
        public static readonly Dictionary<T, int> Indices;
        public static readonly T[] Values;

        static Enum()
        {
            Values = (T[])Enum.GetValues(typeof(T));
            Indices = new Dictionary<T, int>(Values.Length);
            for (var i = 0; i < Values.Length; i++)
            {
                Indices[Values[i]] = i;
            }
        }
    }
}