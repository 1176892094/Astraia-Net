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
public class Blackboard<TKey>
{
    private readonly Dictionary<Type, IStorage> storages = new();
    private readonly Dictionary<TKey, Entry> entries = new();

    private Storage<TValue> GetStorage<TValue>()
    {
        if (!storages.TryGetValue(typeof(TValue), out var storage))
        {
            storage = new Storage<TValue>();
            storages.Add(typeof(TValue), storage);
        }

        return (Storage<TValue>)storage;
    }

    public void Set<TValue>(TKey key, TValue value)
    {
        if (entries.TryGetValue(key, out var entry))
        {
            if (entry.storage is Storage<TValue> storage)
            {
                storage.Set(entry.index, value);
            }
            else
            {
                throw new InvalidOperationException("Blackboard 类型不匹配。");
            }
        }
        else
        {
            var storage = GetStorage<TValue>();
            var index = storage.Add(value);
            entries.Add(key, new Entry(index, storage));
        }
    }

    public TValue Get<TValue>(TKey key)
    {
        if (entries.TryGetValue(key, out var entry))
        {
            if (entry.storage is Storage<TValue> storage)
            {
                return storage.Get(entry.index);
            }
        }

        return default;
    }

    public bool TryGet<TValue>(TKey key, out TValue value)
    {
        if (entries.TryGetValue(key, out var entry))
        {
            if (entry.storage is Storage<TValue> storage)
            {
                value = storage.Get(entry.index);
                return true;
            }
        }

        value = default;
        return false;
    }

    public void Clear()
    {
        foreach (var storage in storages.Values)
        {
            storage.Clear();
        }

        entries.Clear();
    }

    public sealed class Storage<TValue> : IStorage
    {
        private TValue[] items = new TValue[1];
        private int count;

        public int Add(TValue value)
        {
            if (count == items.Length)
            {
                Array.Resize(ref items, items.Length * 2);
            }

            items[count] = value;
            return count++;
        }

        public TValue Get(int index)
        {
            return items[index];
        }

        public void Set(int index, TValue value)
        {
            items[index] = value;
        }

        public void Clear()
        {
            Array.Clear(items, 0, count);
            count = 0;
        }
    }

    private interface IStorage
    {
        void Clear();
    }

    private readonly record struct Entry(int index, IStorage storage);
}