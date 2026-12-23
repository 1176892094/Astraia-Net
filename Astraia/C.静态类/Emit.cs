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

internal static class Emit
{
    private static readonly Dictionary<string, Type> cacheTypes = new();
    private static readonly Dictionary<string, Assembly> assemblies = new();
    private static readonly Dictionary<Type, Dictionary<string, FieldInfo>> fieldData = new();
    private static readonly Dictionary<Type, Dictionary<string, MethodInfo>> methodData = new();
    private static readonly Dictionary<Type, Dictionary<string, PropertyInfo>> propertyData = new();

    private const BindingFlags Static = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static;
    private const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    private const BindingFlags Declared = Static | Instance | BindingFlags.DeclaredOnly;

    public static int ToInt(string name)
    {
        var result = 23;
        foreach (var c in name)
        {
            result = result * 31 + c;
        }

        return result;
    }

    public static Type ToType(string name)
    {
        if (cacheTypes.TryGetValue(name, out var result))
        {
            return result;
        }

        var index = name.LastIndexOf(',');
        if (index < 0)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                result = assembly.GetType(name);
                if (result != null)
                {
                    cacheTypes[name] = result;
                    assemblies[assembly.GetName().Name] = assembly;
                    break;
                }
            }
        }
        else
        {
            var assembly = ToAssembly(name.Substring(index + 1).Trim());
            if (assembly != null)
            {
                result = assembly.GetType(name.Substring(0, index));
                if (result != null)
                {
                    cacheTypes[name] = result;
                }
            }
        }

        return result;
    }

    public static Assembly ToAssembly(string name)
    {
        if (assemblies.TryGetValue(name, out var result))
        {
            return result;
        }

        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (assembly.GetName().Name == name)
            {
                result = assembly;
                assemblies[name] = assembly;
                break;
            }
        }

        return result;
    }

    public static object Invoke(object target, string name, params object[] args)
    {
        var result = target as Type ?? target.GetType();
        var method = GetMethod(result, name, args.Select(r => r.GetType()).ToArray());
        if (method != null)
        {
            return method.Invoke(target is Type ? null : target, args);
        }

        throw new MissingMethodException(result.FullName, name);
    }

    public static object GetValue(object target, string name)
    {
        var source = target as Type ?? target.GetType();
        var field = GetField(source, name);
        if (field != null)
        {
            return field.GetValue(target is Type ? null : target);
        }

        var property = GetProperty(source, name);
        if (property != null)
        {
            return property.GetValue(target is Type ? null : target);
        }

        throw new MissingMemberException(source.FullName, name);
    }

    public static void SetValue(object target, string name, object value)
    {
        var source = target as Type ?? target.GetType();
        var field = GetField(source, name);
        if (field != null)
        {
            field.SetValue(target is Type ? null : target, value);
            return;
        }

        var property = GetProperty(source, name);
        if (property != null)
        {
            property.SetValue(target is Type ? null : target, value);
            return;
        }

        throw new MissingMemberException(source.FullName, name);
    }

    private static MethodInfo GetMethod(Type type, string name, params Type[] args)
    {
        if (!methodData.TryGetValue(type, out var results))
        {
            results = new Dictionary<string, MethodInfo>();
            methodData[type] = results;
        }

        if (!results.TryGetValue(name, out var result))
        {
            for (var current = type; current != null; current = current.BaseType)
            {
                result = current.GetMethod(name, Declared, null, args, null);
                if (result != null)
                {
                    return results[name] = result;
                }
            }

            foreach (var current in type.GetInterfaces())
            {
                result = current.GetMethod(name, Declared, null, args, null);
                if (result != null)
                {
                    return results[name] = result;
                }
            }
        }

        return result;
    }

    private static FieldInfo GetField(Type type, string name)
    {
        if (!fieldData.TryGetValue(type, out var results))
        {
            results = new Dictionary<string, FieldInfo>();
            fieldData[type] = results;
        }

        if (!results.TryGetValue(name, out var result))
        {
            for (var current = type; current != null; current = current.BaseType)
            {
                result = current.GetField(name, Declared);
                if (result != null)
                {
                    return results[name] = result;
                }
            }
        }

        return result;
    }

    private static PropertyInfo GetProperty(Type type, string name)
    {
        if (!propertyData.TryGetValue(type, out var results))
        {
            results = new Dictionary<string, PropertyInfo>();
            propertyData[type] = results;
        }

        if (!results.TryGetValue(name, out var result))
        {
            for (var current = type; current != null; current = current.BaseType)
            {
                result = current.GetProperty(name, Declared);
                if (result != null)
                {
                    return results[name] = result;
                }
            }
        }

        return result;
    }
}