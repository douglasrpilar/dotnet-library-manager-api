using LibraryManager.Common.Exceptions;
using LibraryManager.Common.Validation;
using LibraryManager.Features.Books.Validation;

namespace LibraryManager.Features.Books.Models;

public sealed class BookPartialWriteInput
{
    public string? Title { get; }
    public string? Author { get; }
    public BookGenre? Genre { get; }
    public decimal? Price { get; }
    public int? Stock { get; }

    private BookPartialWriteInput(
        string? title,
        string? author,
        BookGenre? genre,
        decimal? price,
        int? stock)
    {
        Title = title;
        Author = author;
        Genre = genre;
        Price = price;
        Stock = stock;
    }

    public static BookPartialWriteInput Create(BookPartialInput input)
    {
        EnsureValid(input);

        return new BookPartialWriteInput(
            NormalizeAndValidateTextFieldOrNull(input.Title, nameof(input.Title)),
            NormalizeAndValidateTextFieldOrNull(input.Author, nameof(input.Author)),
            input.Genre,
            input.Price,
            input.Stock);
    }

    private static void EnsureValid(BookPartialInput input)
    {
        if (!input.HasAnyValue())
        {
            throw new InvalidInputException("At least one book field must be provided for partial update.");
        }

        InputGuard.EnsureDefinedEnumValue(input.Genre, nameof(input.Genre));

        if (input.Price is decimal price)
        {
            InputGuard.EnsureNonNegative(price, nameof(input.Price));
        }

        if (input.Stock is int stock)
        {
            InputGuard.EnsureNonNegative(stock, nameof(input.Stock));
        }
    }

    private static string? NormalizeAndValidateTextFieldOrNull(string? text, string paramName)
    {
        return text is null
            ? null
            : BookTextField.NormalizeAndValidate(text, paramName);
    }
}
