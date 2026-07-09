using LibraryManager.Common.Criteria;

namespace LibraryManager.Features.Books.Criteria;

public sealed record class BookListCriteria
{
    public BookFilterCriteria? Filter { get; init; }
    public BookSortCriteria Sort { get; init; } = new();
    public PaginationCriteria? Pagination { get; init; }
}
