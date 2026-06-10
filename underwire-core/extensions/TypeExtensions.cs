// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
using System.Reflection;

namespace Underwire.Core.Extensions;

public static class TypeExtensions
{
    public static IEnumerable<PropertyInfo> GetPropertiesWithAttribute<T, TA>(this T entity)
        where T : class
        where TA : Attribute
    {
        return typeof(T).GetPropertiesWithAttribute<TA>();
    }

    public static IEnumerable<PropertyInfo> GetPropertiesWithAttribute<TA>(this Type entityType)
        where TA : Attribute
    {
        IEnumerable<PropertyInfo> props = entityType.GetProperties()
            .Where(p => Attribute.IsDefined(p, typeof(TA)));

        return props;
    }

    // Allows proper generic types display, eg "List<string>" instead of List`1
    public static string GetFormattedName(this Type type)
    {
        if (type.IsGenericType)
        {
            string genericArguments = type.GetGenericArguments()
                                .Select(x => x.Name)
                                .Aggregate((x1, x2) => $"{x1}, {x2}");
            return $"{type.Name.Substring(0, type.Name.IndexOf('`'))}<{genericArguments}>";
        }

        return type.Name;
    }
}
