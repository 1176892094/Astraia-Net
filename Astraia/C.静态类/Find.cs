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

using System.Reflection;

namespace Astraia;

public static class Find
{
    public const BindingFlags Static = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static;
    public const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Assembly GetAssembly(this string name)
    {
        return Emit.GetAssembly(name);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Type GetCache(this string name)
    {
        return Emit.GetCache(name);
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