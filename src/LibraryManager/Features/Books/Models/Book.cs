using System;

namespace LibraryManager.Features.Books.Models;

public class Book
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; private set; } = string.Empty;
    public string Author { get; private set; } = string.Empty;
    public BookGenre Genre { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private Book()
    {
    }

    public static Book Create(BookFullWriteInput input)
    {
        DateTimeOffset timestamp = DateTimeOffset.UtcNow;

        return new Book
        {
            Title = input.Title,
            Author = input.Author,
            Genre = input.Genre,
            Price = input.Price,
            Stock = input.Stock,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
    }

    public void Update(BookFullWriteInput input)
    {
        Title = input.Title;
        Author = input.Author;
        Genre = input.Genre;
        Price = input.Price;
        Stock = input.Stock;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdatePartially(BookPartialWriteInput input)
    {
        if (input.Title is string title)
        {
            Title = title;
        }

        if (input.Author is string author)
        {
            Author = author;
        }

        if (input.Genre is BookGenre genre)
        {
            Genre = genre;
        }

        if (input.Price is decimal price)
        {
            Price = price;
        }

        if (input.Stock is int stock)
        {
            Stock = stock;
        }

        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public BookUniquenessKey GetUniquenessKey(BookPartialWriteInput input)
    {
        string title = input.Title ?? Title;
        string author = input.Author ?? Author;

        return new BookUniquenessKey(title, author);
    }

    public bool MatchesUniquenessKey(BookUniquenessKey key)
    {
        return string.Equals(Title, key.Title, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(Author, key.Author, StringComparison.OrdinalIgnoreCase);
    }
}
