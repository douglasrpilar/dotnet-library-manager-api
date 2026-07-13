using LibraryManager.Common.Validation;
using LibraryManager.Features.Books.Validation;

namespace LibraryManager.Features.Books.Models;

public sealed class BookFullWriteInput
{
    public string Title { get; }
    public string Author { get; }
    public BookGenre Genre { get; }
    public decimal Price { get; }
    public int Stock { get; }

    public BookUniquenessKey UniquenessKey => new(Title, Author);

    private BookFullWriteInput(
        string title,
        string author,
        BookGenre genre,
        decimal price,
        int stock)
    {
        Title = title;
        Author = author;
        Genre = genre;
        Price = price;
        Stock = stock;
    }

    public static BookFullWriteInput Create(BookFullInput input)
    {
        EnsureValid(input);

        return new BookFullWriteInput(
            BookTextField.NormalizeAndValidate(input.Title, nameof(input.Title)),
            BookTextField.NormalizeAndValidate(input.Author, nameof(input.Author)),
            input.Genre,
            input.Price,
            input.Stock);
    }

    private static void EnsureValid(BookFullInput input)
    {
        InputGuard.EnsureDefinedEnumValue(input.Genre, nameof(input.Genre));
        InputGuard.EnsureNonNegative(input.Price, nameof(input.Price));
        InputGuard.EnsureNonNegative(input.Stock, nameof(input.Stock));
    }
}
