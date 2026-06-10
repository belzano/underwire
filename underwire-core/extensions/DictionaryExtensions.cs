// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Extensions;

public static class DictionaryExt
{
    public static void RemoveAll<TK, TV>(this IDictionary<TK, TV> dict, Func<TK, TV, bool> predicate)
    {
        foreach (var key in dict.Keys.ToArray().Where(key => predicate(key, dict[key])))
            dict.Remove(key);
    }

    public static TValue GetValueOrAdd<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue)
    {
        if (dictionary.TryGetValue(key, out TValue? value))
            return value;

        dictionary.Add(key, defaultValue);
        return defaultValue;
    }

    public static void Upsert<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue value)
    {
        if (dictionary.ContainsKey(key))
            dictionary[key] = value;
        else
            dictionary.Add(key, value);
    }

    public static void Incr<TKey>(this IDictionary<TKey, uint> dictionary, TKey key, uint increment = 1)
    {
        if (dictionary.TryGetValue(key, out uint value))
            dictionary[key] = value + increment;
        else
            dictionary.Add(key, increment);
    }

    public static string ToUrlQueryParameters(this IDictionary<string, string> dictionary)
    {
        return dictionary
             .Select(kv => $"{kv.Key}={kv.Value}")
             .StringJoin("&");
    }
}
