// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Extensions;

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

public static class IEnumerableExtensions
{
    public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T?> source)
        where T : class
    {
        foreach (var item in source)
        {
            if (item is not null)
                yield return item;
        }
    }

    public static IEnumerable<T> Ensure<T>([NotNull] this IEnumerable<T?> source, [CallerArgumentExpression("source")] string? paramName = null)
        where T : class
    {
        foreach (var item in source)
        {
            ArgumentNullException.ThrowIfNull(item, $"{paramName}.Item");
            yield return item;
        }
    }

    public static string StringJoin<T>(this IEnumerable<T?> source, string sep = ",")
    {
        return string.Join(sep, source);
    }

    public static string StringJoin<T>(this IEnumerable<T?> source, Func<T?, string> func, string sep = ",")
    {
        return string.Join(sep, source.Select(func));
    }

    public static IEnumerable<IEnumerable<T>> Batch<T>(this IEnumerable<T> source, int maxBatchSize)
    {
        return source.Select((item, idx) => new { item, idx })
                    .GroupBy(x => x.idx / maxBatchSize)
                    .Select(g => g.Select(x => x.item));
    }

    public static T AddAndGet<T, TBase>(this List<TBase> source, T item)
        where T : TBase
    {
        source.Add(item);
        return item;
    }
}
