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
    [ThreadStatic] private static Deduce deduce;

    public static Deduce Deduce => deduce ??= new Deduce(DateTime.Now.Ticks);

    public static int Next()
    {
        return Deduce.Next();
    }

    public static int Next(int max)
    {
        return Deduce.Next(max);
    }

    public static int Next(int min, int max)
    {
        return Deduce.Next(min, max);
    }

    public static int Sign(int min, int max)
    {
        return Deduce.Sign(min, max);
    }

    public static int Integer()
    {
        return Deduce.GetHashCode();
    }

    public static Fixation Next(Fixation max)
    {
        return Deduce.Next(max);
    }

    public static Fixation Next(Fixation min, Fixation max)
    {
        return Deduce.Next(min, max);
    }

    public static Fixation Sign(Fixation min, Fixation max)
    {
        return Deduce.Sign(min, max);
    }

    public static Fixation Percent()
    {
        return Deduce.Next(100f);
    }

    public static T Next<T>(IList<T> source)
    {
        return Deduce.Next(source);
    }

    public static T Next<T>(IEnumerable<T> source)
    {
        return Deduce.Next(source);
    }

    public static T Next<T>() where T : unmanaged, Enum
    {
        return Deduce.Next<T>();
    }

    public static T Next<T>(T maxValue) where T : unmanaged, Enum
    {
        return Deduce.Next(maxValue);
    }

    public static T Next<T>(T minValue, T maxValue) where T : unmanaged, Enum
    {
        return Deduce.Next(minValue, maxValue);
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
}

internal static class Enum<T> where T : unmanaged, Enum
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