namespace LibraryManager.Features.Books.Models;

public sealed record class BookPartialInput
{
    public string? Title { get; init; }
    public string? Author { get; init; }
    public BookGenre? Genre { get; init; }
    public decimal? Price { get; init; }
    public int? Stock { get; init; }

    public bool HasAnyValue()
    {
        return Title is not null
            || Author is not null
            || Genre is not null
            || Price is not null
            || Stock is not null;
    }
}
