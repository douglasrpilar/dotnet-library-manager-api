namespace LibraryManager.Features.Books.Models;

public sealed record class BookPatchInput
{
    public string? Title { get; init; }
    public string? Author { get; init; }
    public BookGenre? Genre { get; init; }
    public decimal? Price { get; init; }
    public int? Stock { get; init; }
}
