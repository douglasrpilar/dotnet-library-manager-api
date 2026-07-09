using System;

namespace LibraryManager.Features.Books.Dtos.Responses;

public sealed record class BookAttributesResponse
{
    public required string Title { get; init; }
    public required string Author { get; init; }
    public required BookGenreResponse Genre { get; init; }
    public required decimal Price { get; init; }
    public required int Stock { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required DateTimeOffset UpdatedAt { get; init; }
}
