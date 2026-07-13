using System;

namespace LibraryManager.Features.Books.Models;

public sealed record class BookSnapshot
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
    public required BookGenre Genre { get; init; }
    public required decimal Price { get; init; }
    public required int Stock { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset UpdatedAt { get; init; }
}
