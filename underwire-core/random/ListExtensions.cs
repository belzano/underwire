// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------
namespace Underwire.Core.Random;

using System;
using System.Collections.Generic;

public static class ListExtensions
{
    public static T? PickRandomItem<T>(this List<T> source, Random random)
    {
        if (source.Count == 0)
        {
            return default(T);
        }

        int index = (int)(source.Count * random.NextDouble());
        return source[index];
    }
}

