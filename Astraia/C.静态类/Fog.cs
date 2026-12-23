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

internal static class Fog
{
    private static readonly List<Node> nodes = new();

    public static void SetUp(string input)
    {
        nodes.Clear();
        nodes.Add(new Node());

        if (string.IsNullOrEmpty(input))
        {
            return;
        }

        var start = 0;
        for (var i = 0; i <= input.Length; i++)
        {
            if (i == input.Length || input[i] == '\n')
            {
                var count = i - start;
                if (count > 0)
                {
                    var word = input.Substring(start, count).Trim();
                    if (word.Length > 0)
                    {
                        Add(word);
                    }
                }

                start = i + 1;
            }
        }

        Enqueue();
    }

    private static void Add(string word)
    {
        var current = 0;

        foreach (var c in word)
        {
            if (!nodes[current].Next.TryGetValue(c, out var next))
            {
                next = nodes.Count;
                nodes[current].Next.Add(c, next);
                nodes.Add(new Node());
            }

            current = next;
        }

        nodes[current].Length = Math.Max(nodes[current].Length, word.Length);
    }

    private static void Enqueue()
    {
        var queue = new Queue<int>();

        foreach (var item in nodes[0].Next)
        {
            queue.Enqueue(item.Value);
            nodes[item.Value].Index = 0;
        }

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var (c, child) in nodes[current].Next)
            {
                queue.Enqueue(child);

                var index = nodes[current].Index;

                int next;
                while (index != 0 && !nodes[index].Next.TryGetValue(c, out next))
                {
                    index = nodes[index].Index;
                }

                nodes[child].Index = nodes[index].Next.TryGetValue(c, out next) ? next : 0;

                var item = nodes[child].Index;

                nodes[child].Length = Math.Max(nodes[child].Length, nodes[item].Length);
            }
        }
    }

    public static string Mask(string input, char mask)
    {
        if (!string.IsNullOrEmpty(input))
        {
            var output = new char[input.Length];
            if (Execute(input, output, mask))
            {
                return new string(output);
            }
        }

        return input;
    }

    private static bool Execute(string input, char[] output, char mask)
    {
        input.CopyTo(0, output, 0, input.Length);

        var bad = false;

        var state = 0;

        for (var i = 0; i < input.Length; i++)
        {
            state = Move(state, input[i]);

            var count = nodes[state].Length;

            if (count > 0)
            {
                bad = true;

                var start = i - count + 1;

                for (var j = start; j <= i; j++)
                {
                    output[j] = mask;
                }
            }
        }

        return bad;
    }

    private static int Move(int state, char c)
    {
        int next;
        while (state != 0)
        {
            if (nodes[state].Next.TryGetValue(c, out next))
            {
                return next;
            }

            state = nodes[state].Index;
        }

        return nodes[0].Next.TryGetValue(c, out next) ? next : 0;
    }

    public static string Min(string result, int count, string mask)
    {
        var width = 0;
        var value = result.Length;

        for (var i = 0; i < value; i++)
        {
            width += result[i] > 255 ? 2 : 1;
        }

        if (width <= count)
        {
            return result + new string(' ', count - width);
        }

        var index = 0;
        var current = 0;

        while (index < value)
        {
            var w = result[index] > 255 ? 2 : 1;

            if (current + w + mask.Length > count)
            {
                break;
            }

            current += w;
            index++;
        }

        return result.Substring(0, index) + mask;
    }

    public static string Max(string result, int count)
    {
        var value = string.Empty;
        var input = 0;

        foreach (var c in result)
        {
            var width = c > 255 ? 2 : 1;
            if (input + width > count)
            {
                break;
            }

            input += width;
            value += c;
        }

        return value;
    }

    private sealed class Node
    {
        public readonly Dictionary<char, int> Next = new();
        public int Index;
        public int Length;
    }
}