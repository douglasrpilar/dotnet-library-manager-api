using System.Linq;

namespace LibraryManager.Common.Normalization;

public static class InputNormalizer
{
    public static string? Normalize(string? value)
    {
        return value?.Trim() is { Length: > 0 } normalizedValue
            ? normalizedValue
            : null;
    }

    public static T[]? Normalize<T>(T[]? value)
        where T : notnull
    {
        if (value is not { Length: > 0 })
        {
            return null;
        }

        var normalizedValue = value
            .Distinct()
            .ToArray();

        return normalizedValue.Length > 0
            ? normalizedValue
            : null;
    }
}
