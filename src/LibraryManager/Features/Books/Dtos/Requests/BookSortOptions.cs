using LibraryManager.Common.Sorting;
using LibraryManager.Features.Books.Sorting;

namespace LibraryManager.Features.Books.Dtos.Requests;

public sealed record class BookSortOptions
{
    public BookSortField Field { get; init; } = BookSortField.CreatedAt;
    public SortDirection Direction { get; init; } = SortDirection.Desc;
}
