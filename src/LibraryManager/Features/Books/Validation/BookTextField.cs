using LibraryManager.Common.Exceptions;
using LibraryManager.Common.Normalization;
using LibraryManager.Common.Validation;
using LibraryManager.Features.Books.Constants;

namespace LibraryManager.Features.Books.Validation;

internal static class BookTextField
{
    public static string NormalizeAndValidate(string? text, string paramName)
    {
        string? normalizedText = InputNormalizer.Normalize(text);

        if (normalizedText is null)
        {
            throw new InvalidInputException($"{paramName} must contain non-white-space characters.");
        }

        InputGuard.EnsureTextLengthWithinRange(
            normalizedText,
            BookValidationRules.TextMinLength,
            BookValidationRules.TextMaxLength,
            paramName);

        return normalizedText;
    }
}
