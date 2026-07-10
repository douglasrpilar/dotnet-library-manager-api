using System;
using System.Numerics;
using LibraryManager.Common.Exceptions;

namespace LibraryManager.Common.Validation;

public static class InputGuard
{
    public static void EnsureNotBlank(string? value, string paramName)
    {
        if (value?.Trim() is { Length: 0 })
        {
            throw new InvalidInputException($"{paramName} cannot be empty or contain only white-space characters.");
        }
    }

    public static void EnsureNonNegative<T>(T value, string paramName)
        where T : struct, INumber<T>
    {
        if (value < T.Zero)
        {
            throw new InvalidInputException($"{paramName} cannot be negative.");
        }
    }

    public static void EnsureNonNegative<T>(T? value, string paramName)
       where T : struct, INumber<T>
    {
        if (value is null)
        {
            return;
        }

        EnsureNonNegative(value.Value, paramName);
    }

    public static void EnsureWithinRange<T>(T value, T minValue, T maxValue, string paramName)
        where T : struct, INumber<T>
    {
        if (value < minValue || value > maxValue)
        {
            throw new InvalidInputException($"{paramName} must be between {minValue} and {maxValue}.");
        }
    }

    public static void EnsureWithinRange(string value, int minLength, int maxLength, string paramName)
    {
        if (value.Length < minLength || value.Length > maxLength)
        {
            throw new InvalidInputException($"{paramName} length must be between {minLength} and {maxLength} characters.");
        }
    }

    public static void EnsureValidRange<TValue>(
        TValue? minValue,
        TValue? maxValue,
        string minParamName,
        string maxParamName)
        where TValue : struct, IComparable<TValue>
    {
        if (minValue is not TValue min || maxValue is not TValue max)
        {
            return;
        }

        if (min.CompareTo(max) > 0)
        {
            throw new InvalidInputException($"{minParamName} cannot be greater than {maxParamName}.");
        }
    }
}
