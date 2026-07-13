using System;
using System.Numerics;
using LibraryManager.Common.Exceptions;

namespace LibraryManager.Common.Validation;

public static class InputGuard
{
    public static void EnsureNotBlankWhenProvided(string? value, string paramName)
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

    public static void EnsureNumberWithinRange<T>(T number, T minValue, T maxValue, string paramName)
        where T : struct, INumber<T>
    {
        if (number < minValue || number > maxValue)
        {
            throw new InvalidInputException($"{paramName} must be between {minValue} and {maxValue}.");
        }
    }

    public static void EnsureTextLengthWithinRange(string text, int minLength, int maxLength, string paramName)
    {
        if (text.Length < minLength || text.Length > maxLength)
        {
            throw new InvalidInputException($"{paramName} length must be between {minLength} and {maxLength} characters.");
        }
    }

    public static void EnsureMinLessThanOrEqualToMax<T>(
        T? minValue,
        T? maxValue,
        string minParamName,
        string maxParamName)
        where T : struct, IComparable<T>
    {
        if (minValue is not T min || maxValue is not T max)
        {
            return;
        }

        if (min.CompareTo(max) > 0)
        {
            throw new InvalidInputException($"{minParamName} cannot be greater than {maxParamName}.");
        }
    }

    public static void EnsureDefinedEnumValue<TEnum>(TEnum value, string paramName)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new InvalidInputException($"{paramName} must be a valid {typeof(TEnum).Name} value.");
        }
    }

    public static void EnsureDefinedEnumValue<TEnum>(TEnum? value, string paramName)
        where TEnum : struct, Enum
    {
        if (value is null)
        {
            return;
        }

        EnsureDefinedEnumValue(value.Value, paramName);
    }

    public static void EnsureDefinedEnumValues<TEnum>(TEnum[]? values, string paramName)
        where TEnum : struct, Enum
    {
        if (values is null)
        {
            return;
        }

        foreach (TEnum value in values)
        {
            EnsureDefinedEnumValue(value, paramName);
        }
    }
}
