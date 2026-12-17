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

internal static class Text
{
    [ThreadStatic] private static UTF8Encoding encoding;

    private static UTF8Encoding Encoding => encoding ??= new UTF8Encoding(false, true);

    public static byte[] GetBytes(string message)
    {
        return Encoding.GetBytes(message);
    }

    public static int GetBytes(string message, int count, byte[] buffer, int index)
    {
        return Encoding.GetBytes(message, 0, count, buffer, index);
    }

    public static string GetString(byte[] bytes)
    {
        return Encoding.GetString(bytes);
    }

    public static string GetString(byte[] bytes, int index, int count)
    {
        return Encoding.GetString(bytes, index, count);
    }

    public static int GetMaxByteCount(int count)
    {
        return Encoding.GetMaxByteCount(count);
    }

    public static string Compress(string data)
    {
        if (!string.IsNullOrEmpty(data))
        {
            var reason = Compress(GetBytes(data));
            return Convert.ToBase64String(reason);
        }

        return data;
    }

    public static string Decompress(string data)
    {
        if (!string.IsNullOrEmpty(data))
        {
            var reason = Convert.FromBase64String(data);
            return GetString(Decompress(reason));
        }

        return data;
    }

    public static byte[] Compress(byte[] bytes)
    {
        if (bytes != null && bytes.Length != 0)
        {
            using var output = new MemoryStream();
            using (var gzip = new GZipStream(output, CompressionMode.Compress, true))
            {
                gzip.Write(bytes, 0, bytes.Length);
            }

            return output.ToArray();
        }

        return bytes;
    }

    public static byte[] Decompress(byte[] bytes)
    {
        if (bytes != null && bytes.Length != 0)
        {
            using var input = new MemoryStream(bytes);
            using var gzip = new GZipStream(input, CompressionMode.Decompress);
            using var output = new MemoryStream();
            gzip.CopyTo(output);
            return output.ToArray();
        }

        return bytes;
    }
}