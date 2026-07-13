using LibraryManager.Common.Criteria;

namespace LibraryManager.Features.Books.Criteria;

public sealed record class BookListCriteria
{
    public BookFilterCriteria? Filter { get; init; }
    public required BookSortCriteria Sort { get; init; }
    public PaginationCriteria? Pagination { get; init; }
}
