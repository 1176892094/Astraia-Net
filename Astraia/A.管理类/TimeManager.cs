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

public static class TimeManager
{
    private const int LENGTH = 256;
    private const int RENDER = 0;
    private const int PHYSIC = 1;
    private const int ACCEPT = 2;

    private static readonly IAwaiter[] items = new IAwaiter[3 * LENGTH];
    private static readonly Fixation[] steps = new Fixation[3];
    private static readonly int[] nodes = new int[3];

    private static DateTime Today;
    private static DateTime Tomorrow;

    private static TimeSpan Timestamp;
    private static TimeSpan Countdown;

    private static bool Initialized;
    private static float StartTime;

    public static void Login(DateTime dateTime, float elapseTime)
    {
        Today = dateTime.Date;
        Tomorrow = Today.AddDays(1);

        Countdown = Tomorrow - dateTime;
        Timestamp = Countdown;
        StartTime = elapseTime;
        Initialized = true;
    }

    public static TimeSpan GetCountdown(DateTime endTime)
    {
        return endTime - Tomorrow + Countdown;
    }

    public static void ElapseUpdate(float elapseTime)
    {
        if (Initialized)
        {
            var elapsed = elapseTime - StartTime;
            Countdown = Timestamp - TimeSpan.FromSeconds(elapsed);

            while (Countdown <= TimeSpan.Zero)
            {
                Today = Tomorrow;
                Tomorrow = Today.AddDays(1);

                Countdown += Tomorrow - Today;

                EventManager.Invoke(new TomorrowModified(Tomorrow));
            }

            Timestamp = Countdown;
            StartTime = elapseTime;
        }
    }

    public static void RenderUpdate(Fixation elapseTime)
    {
        UpdateInternal(RENDER, elapseTime);
    }

    public static void PhysicUpdate(Fixation elapseTime)
    {
        UpdateInternal(PHYSIC, elapseTime);
    }

    public static void AcceptUpdate(Fixation elapseTime)
    {
        UpdateInternal(ACCEPT, elapseTime);
    }

    private static void UpdateInternal(int offset, Fixation elapseTime)
    {
        var index = offset * LENGTH;
        var count = nodes[offset];

        steps[offset] = elapseTime;
        for (var i = count - 1; i >= 0; i--)
        {
            items[index + i].Update(elapseTime);
        }
    }

    internal static void Dispose()
    {
        Initialized = false;
        Array.Clear(items, 0, items.Length);
        Array.Clear(steps, 0, steps.Length);
        Array.Clear(nodes, 0, nodes.Length);
    }

    internal static void Register<T>(T item) where T : IAwaiter
    {
        var module = item.Index;

        var offset = module * LENGTH;

        var count = nodes[module];

        var id = offset + count;

        nodes[module]++;

        item.Id = id;

        items[id] = item;
    }

    internal static void UnRegister<T>(T item) where T : IAwaiter
    {
        var module = item.Index;

        var offset = module * LENGTH;

        var count = --nodes[module];

        var last = offset + count;

        if (item.Id != last)
        {
            var swap = items[last];

            items[item.Id] = swap;

            swap.Id = item.Id;
        }

        items[last] = null;

        item.Id = -1;
    }

    internal static T Render<T>(T item) where T : IAwaiter
    {
        if (item.Index != RENDER)
        {
            UnRegister(item);
            item.Index = RENDER;
            Register(item);
        }

        item.Reload(steps[RENDER]);
        return item;
    }

    internal static T Physic<T>(T item) where T : IAwaiter
    {
        if (item.Index != PHYSIC)
        {
            UnRegister(item);
            item.Index = PHYSIC;
            Register(item);
        }

        item.Reload(steps[PHYSIC]);
        return item;
    }

    internal static T Accept<T>(T item) where T : IAwaiter
    {
        if (item.Index != ACCEPT)
        {
            UnRegister(item);
            item.Index = ACCEPT;
            Register(item);
        }

        item.Reload(steps[ACCEPT]);
        return item;
    }
}

internal interface IAwaiter
{
    int Id { get; set; }
    int Index { get; set; }
    void Update(Fixation elapseTime);
    void Reload(Fixation elapseTime);
}