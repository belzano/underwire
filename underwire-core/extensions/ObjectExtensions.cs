// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Extensions;

using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

public static class ObjectExtensions
{
    public static T Ensure<T>([NotNull] this T? argument, [CallerArgumentExpression("argument")] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(argument, paramName);
        return argument;
    }

    public static T Ensure<T>([NotNull] this Nullable<T> argument, [CallerArgumentExpression("argument")] string? paramName = null)
       where T : struct
    {
        if (!argument.HasValue)
        {
            throw new ArgumentNullException(paramName);
        }

        return argument.Value;
    }

    public static string ToJsonLine<T>(this T? value)
        where T : class
    {
        if (value is null)
            return "null";

        var options = new JsonWriterOptions
        {
            Indented = false,
        };

        ArrayBufferWriter<byte> bufferWriter = new ArrayBufferWriter<byte>();
        using (Utf8JsonWriter jsonWriter = new Utf8JsonWriter(bufferWriter, options))
        {
            JsonSerializer.Serialize(jsonWriter, value, value.GetType());
        }

        ReadOnlySpan<byte> byteSpan = bufferWriter.WrittenSpan;
        return Encoding.UTF8.GetString(byteSpan);
    }
}

public static class ClassExtensions
{
    public static TResult? Transform<TResult, T>(this T value, Func<T, TResult?> converter)
        where TResult : class
    {
        return converter(value);
    }
}

public static class StructExtensions
{
    public static TResult Transform<TResult, T>(this T value, Func<T, TResult> converter)
        where TResult : struct
    {
        return converter(value);
    }

    public static Nullable<TResult> Transform<TResult, T>(this T value, Func<T, TResult?> converter)
    where TResult : struct
    {
        return converter(value);
    }
}
