namespace LibraryManager.Features.Books.Criteria;

public sealed record class BookListCriteria
{
    public BookSortCriteria Sort { get; init; } = new();
    public BookFilterCriteria Filter { get; init; } = new();
}
