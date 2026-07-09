namespace LibraryManager.Features.Books.Dtos.Responses;

public sealed record class BookGenreResponse
{
    public required int Id { get; init; }
    public required string Name { get; init; }
}
