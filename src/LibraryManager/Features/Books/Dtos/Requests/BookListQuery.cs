namespace LibraryManager.Features.Books.Dtos.Requests;

public sealed record class BookListQuery
{
    public BookSortOptions Sort { get; init; } = new();
    public BookFilterOptions Filter { get; init; } = new();
}
