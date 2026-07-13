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

    public static T[]? Normalize<T>(T[]? values)
        where T : notnull
    {
        if (values is not { Length: > 0 })
        {
            return null;
        }

        var normalizedValues = values
            .Distinct()
            .ToArray();

        return normalizedValues.Length > 0
            ? normalizedValues
            : null;
    }
}
