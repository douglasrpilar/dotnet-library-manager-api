using LibraryManager.Common.Sorting;
using LibraryManager.Features.Books.Sorting;

namespace LibraryManager.Features.Books.Criteria;

public sealed record class BookSortCriteria
{
    public BookSortField Field { get; init; } = BookSortField.CreatedAt;
    public SortDirection Direction { get; init; } = SortDirection.Desc;
}
