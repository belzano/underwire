// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Extensions;

using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

public static partial class StringExtensions
{
    [GeneratedRegex("{[a-zA-Z]*}")]
    private static partial Regex ReplaceRegex();

    public static string FormatWithContext(this string sourceText, Dictionary<string, string> context, string? defaultReplacement = null)
    {
        var provider = (string key) => context.TryGetValue(key, out string? replacement) ? replacement : null;
        return sourceText.FormatWithProvider(provider, defaultReplacement);
    }

    public static string FormatWithProvider(this string sourceText, Func<string, string?> provider, string? defaultReplacement = null)
    {
        MatchEvaluator evaluator = (Match m) =>
        {
            string key = m.Value.Substring(1, m.Value.Length - 2);
            string? replacement = provider(key);
            if (replacement is not null)
            {
                return replacement;
            }

            return defaultReplacement ?? m.Value;
        };

        string workingCopy = new string(sourceText.ToCharArray());
        string result = ReplaceRegex().Replace(workingCopy, evaluator);

        return result;
    }

    public static Guid HashToGuid(this string sourceText)
    {
        byte[] sourceBytes = Encoding.UTF8.GetBytes(sourceText);
        byte[] hashBytes = SHA256.HashData(sourceBytes);

        var newGuid = new byte[16];
        Array.Copy(hashBytes, 0, newGuid, 0, 16);
        return new Guid(newGuid);
    }

    public static string EncodeToBase64(this string text)
    {
        byte[] raw = Encoding.UTF8.GetBytes(text);
        return Convert.ToBase64String(raw);
    }

    public static string DecodeFromBase64(this string encoded)
    {
        byte[] raw = Convert.FromBase64String(encoded);
        return Encoding.UTF8.GetString(raw);
    }

    public static string SubstringOrLess(this string text, int startIndex, int maxLength)
    {
        int length = Math.Min(maxLength, text.Length) - startIndex;
        return text.Substring(startIndex, length);
    }

    public static string? NullifyIfEmpty(this string? text)
    {
        if (string.IsNullOrEmpty(text))
            return null;
        return text;
    }
}
