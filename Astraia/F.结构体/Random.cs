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
public record struct Random(int value)
{
    private int value = value;

    public int Next()
    {
        var x = (uint)value;

        x ^= x << 13;
        x ^= x >> 17;
        x ^= x << 5;

        value = (int)x;
        return value;
    }

    public int Next(int max)
    {
        if (max <= 0)
        {
            return 0;
        }

        return (int)((uint)Next() % (uint)max);
    }

    public int Next(int min, int max)
    {
        if (min == max)
        {
            return min;
        }

        if (min > max)
        {
            (min, max) = (max, min);
        }

        return checked(min + Next(max - min));
    }

    public int Sign(int max)
    {
        if (Next(2) == 0)
        {
            return Next(max);
        }

        return -Next(max);
    }

    public int Sign(int min, int max)
    {
        if (Next(2) == 0)
        {
            return Next(min, max);
        }

        return -Next(min, max);
    }

    public Fixation Next(Fixation max)
    {
        return new Fixation(Next(max.value));
    }

    public Fixation Next(Fixation min, Fixation max)
    {
        return new Fixation(Next(min.value, max.value));
    }

    public Fixation Sign(Fixation max)
    {
        return new Fixation(Sign(max.value));
    }

    public Fixation Sign(Fixation min, Fixation max)
    {
        return new Fixation(Sign(min.value, max.value));
    }

    public static implicit operator int(Random random)
    {
        return random.value;
    }

    public static implicit operator Random(int value)
    {
        return new Random(value);
    }
}