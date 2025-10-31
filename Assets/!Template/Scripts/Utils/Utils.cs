using System.Collections;
using UnityEngine;
using System;
using System.Linq;

public static class Utils
{
    private static readonly System.Random _random = new();

    public static T GetRandomValue<T>() where T : Enum
    {
        var values = Enum.GetValues(typeof(T)).Cast<T>().ToArray();
        return values[_random.Next(values.Length)];
    }

    public static T GetRandomEnumValue<T>(this T _) where T : Enum
    {
        var values = Enum.GetValues(typeof(T)).Cast<T>().ToArray();
        return values[_random.Next(values.Length)];
    }

    public static T GetRandomExcept<T>(T[] source, params T[] exclude)
    {
        if (source == null || source.Length == 0)
            throw new ArgumentException("Source array cannot be null or empty.", nameof(source));

        var filtered = source.Where(x => !exclude.Contains(x)).ToArray();
        if (filtered.Length == 0)
            throw new InvalidOperationException("No available elements after applying exclusions.");

        return filtered[_random.Next(filtered.Length)];
    }
}