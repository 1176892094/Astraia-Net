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

    private static readonly Dictionary<int, ISavable> saves = new Dictionary<int, ISavable>();
    private static readonly IAwaiter[] items = new IAwaiter[3 * LENGTH];
    private static readonly Fixation[] steps = new Fixation[3];
    private static readonly int[] nodes = new int[3];

    private static DateTime today;
    private static DateTime tomorrow;

    private static TimeSpan timestamp;
    private static TimeSpan countdown;

    private static bool initialized;
    private static float startTime;

    public static void Login(DateTime dateTime, float elapseTime)
    {
        today = dateTime.Date;
        tomorrow = today.AddDays(1);

        countdown = tomorrow - dateTime;
        timestamp = countdown;
        startTime = elapseTime;
        initialized = true;
    }

    public static void SetDirty(ISavable save)
    {
        saves[save.GetHashCode()] = save;
    }

    public static TimeSpan GetCountdown(DateTime endTime)
    {
        return endTime - tomorrow + countdown;
    }

    public static void ElapseUpdate(float elapseTime)
    {
        if (initialized)
        {
            var elapsed = elapseTime - startTime;
            countdown = timestamp - TimeSpan.FromSeconds(elapsed);

            while (countdown <= TimeSpan.Zero)
            {
                today = tomorrow;
                tomorrow = today.AddDays(1);

                countdown += tomorrow - today;
                EventManager.Invoke(new TomorrowModified(tomorrow));
            }

            timestamp = countdown;
            startTime = elapseTime;
        }

        foreach (var save in saves.Values)
        {
            save.Savable();
        }

        saves.Clear();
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
        saves.Clear();
        initialized = false;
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