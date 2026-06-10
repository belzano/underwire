// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Extensions;

public static class TaskExtensions
{
    public static async Task<Dictionary<TK, TV>> WhenAll<TK, TV>(this IEnumerable<TK> keys, Func<TK, Task<TV>> func)
        where TK : notnull
        where TV : class?
    {
        var tasks = keys.Distinct().Select(async key => new { Key = key, Value = await func(key) }).ToList();
        var results = await Task.WhenAll(tasks);
        return results.ToDictionary(pair => pair.Key, pair => pair.Value);
    }

    public static async Task<Dictionary<TK, TV>> WhenAll<TK, TV>(this Dictionary<TK, Task<TV>> keyTaskPairs)
        where TK : notnull
        where TV : class?
    {
        var tasks = keyTaskPairs.Select(async kv => new { Key = kv.Key, Value = await kv.Value }).ToList();
        var results = await Task.WhenAll(tasks);
        return results.ToDictionary(pair => pair.Key, pair => pair.Value);
    }

    public static Task WhenAllThrottled(this IEnumerable<Task> tasks, int maxParallelism, CancellationToken cancellationToken)
    {
        return tasks.Select(t => new ValueTask(t)).WhenAllThrottled(maxParallelism, cancellationToken);
    }

    public static Task WhenAllThrottled(this IEnumerable<ValueTask> tasks, int maxParallelism, CancellationToken cancellationToken)
    {
        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = maxParallelism,
            CancellationToken = cancellationToken
        };
        return Parallel.ForEachAsync(tasks, options, (task, ct) => task);
    }

    public static Task HandleException(this Task task, Action<Exception> action)
    {
        return task.HandleException<Exception>(action);
    }

    public static async Task HandleException<TException>(this Task task, Action<TException> action)
        where TException : Exception
    {
        try
        {
            await task;
        }
        catch (Exception ex) when (ex is TException)
        {
            action((TException)ex);
        }
    }

    public static Task<T?> HandleException<T>(this Task<T?> task, Action<Exception> action)
         where T : class
    {
        return task.HandleException<T, Exception>(action);
    }

    public static async Task<T?> HandleException<T, TException>(this Task<T?> task, Action<TException> action)
        where TException : Exception
        where T : class
    {
        try
        {
            return await task;
        }
        catch (Exception ex) when (ex is TException)
        {
            action((TException)ex);
        }

        return default(T);
    }
}
