using System;
using LibraryManager.Common.Normalization;
using LibraryManager.Common.Validation;
using LibraryManager.Features.Books.Constants;

namespace LibraryManager.Features.Books.Models;

public class Book
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required BookGenre Genre { get; set; }
    public required decimal Price { get; set; }
    public required int Stock { get; set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private Book()
    {
    }

    public static Book Create(BookCreateInput input)
    {
        EnsureValidInput(input);

        return new Book
        {
            Title = InputNormalizer.Normalize(input.Title)!,
            Author = InputNormalizer.Normalize(input.Author)!,
            Genre = input.Genre,
            Price = input.Price,
            Stock = input.Stock
        };
    }

    public void Update(BookUpdateInput input)
    {
        EnsureValidInput(input);

        Title = InputNormalizer.Normalize(input.Title)!;
        Author = InputNormalizer.Normalize(input.Author)!;
        Genre = input.Genre;
        Price = input.Price;
        Stock = input.Stock;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void ApplyPatch(BookPatchInput input)
    {
        if (input.Title is string title)
        {
            EnsureValidTextField(title, nameof(input.Title));
            Title = InputNormalizer.Normalize(title)!;
        }

        if (input.Author is string author)
        {
            EnsureValidTextField(author, nameof(input.Author));
            Author = InputNormalizer.Normalize(author)!;
        }

        if (input.Genre is BookGenre genre)
        {
            Genre = genre;
        }

        if (input.Price is decimal price)
        {
            InputGuard.EnsureNonNegative(price, nameof(input.Price));
            Price = price;
        }

        if (input.Stock is int stock)
        {
            InputGuard.EnsureNonNegative(stock, nameof(input.Stock));
            Stock = stock;
        }

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static void EnsureValidInput(BookCreateInput input)
    {
        EnsureValidTextField(input.Title, nameof(input.Title));
        EnsureValidTextField(input.Author, nameof(input.Author));
        InputGuard.EnsureNonNegative(input.Price, nameof(input.Price));
        InputGuard.EnsureNonNegative(input.Stock, nameof(input.Stock));
    }

    private static void EnsureValidInput(BookUpdateInput input)
    {
        EnsureValidTextField(input.Title, nameof(input.Title));
        EnsureValidTextField(input.Author, nameof(input.Author));
        InputGuard.EnsureNonNegative(input.Price, nameof(input.Price));
        InputGuard.EnsureNonNegative(input.Stock, nameof(input.Stock));
    }

    private static void EnsureValidTextField(string value, string paramName)
    {
        InputGuard.EnsureWithinRange(
            value,
            BookValidationRules.TextMinLength,
            BookValidationRules.TextMaxLength,
            paramName);
    }
}
