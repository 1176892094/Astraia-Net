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

public static class Find
{
    public const BindingFlags Static = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static;
    public const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsNullOrEmpty(this string result)
    {
        return string.IsNullOrEmpty(result);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsNullOrWhiteSpace(this string result)
    {
        return string.IsNullOrWhiteSpace(result);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Format(this string format, object arg1)
    {
        return string.Format(format, arg1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Format(this string format, object arg1, object arg2)
    {
        return string.Format(format, arg1, arg2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Format(this string format, object arg1, object arg2, object arg3)
    {
        return string.Format(format, arg1, arg2, arg3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Format(this string format, params object[] args)
    {
        return string.Format(format, args);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Concat(this string format, object arg1)
    {
        return string.Concat(format, arg1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Concat(this string format, object arg1, object arg2)
    {
        return string.Concat(format, arg1, arg2);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Concat(this string format, object arg1, object arg2, object arg3)
    {
        return string.Concat(format, arg1, arg2, arg3);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Concat(this string format, params object[] args)
    {
        return string.Concat(format, args);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Mask(this string result, char mask = '*')
    {
        return Fog.Mask(result, mask);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Min(this string result, int count, string mask = "")
    {
        return Fog.Min(result, count, mask);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Max(this string result, int count)
    {
        return Fog.Max(result, count);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToInt(this string name)
    {
        return Emit.ToInt(name);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Type ToType(this string name)
    {
        return Emit.ToType(name);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Assembly ToAssembly(this string name)
    {
        return Emit.ToAssembly(name);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetBit(this int item, int shift, int bits)
    {
        return (item >> shift) & ((1 << bits) - 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int SetBit(this int item, int shift, int bits, int value)
    {
        return (item & ~(((1 << bits) - 1) << shift)) | ((value & ((1 << bits) - 1)) << shift);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long GetBit(this long item, int shift, int bits)
    {
        return (item >> shift) & ((1L << bits) - 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long SetBit(this long item, int shift, int bits, int value)
    {
        return (item & ~(((1L << bits) - 1) << shift)) | ((value & ((1L << bits) - 1)) << shift);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static object GetValue(this object target, string name)
    {
        return Emit.GetValue(target, name);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static T GetValue<T>(this object target, string name)
    {
        return (T)Emit.GetValue(target, name);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void SetValue(this object target, string name, object value)
    {
        Emit.SetValue(target, name, value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void SetValue<T>(this object target, string name, T value)
    {
        Emit.SetValue(target, name, value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static object Invoke(this object target, string name, params object[] args)
    {
        return Emit.Invoke(target, name, args);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static T Invoke<T>(this object target, string name, params object[] args)
    {
        return (T)Emit.Invoke(target, name, args);
    }
}