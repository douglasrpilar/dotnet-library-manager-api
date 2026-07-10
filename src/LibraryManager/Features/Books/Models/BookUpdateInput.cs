namespace LibraryManager.Features.Books.Models;

public sealed record class BookUpdateInput
{
    public required string Title { get; init; }
    public required string Author { get; init; }
    public required BookGenre Genre { get; init; }
    public required decimal Price { get; init; }
    public required int Stock { get; init; }
}
