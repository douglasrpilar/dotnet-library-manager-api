using LibraryManager.Common.Sorting;
using LibraryManager.Common.Validation;
using LibraryManager.Features.Books.Sorting;

namespace LibraryManager.Features.Books.Criteria;

public sealed record class BookSortCriteria
{
    public BookSortField Field { get; } = BookSortField.CreatedAt;
    public SortDirection Direction { get; } = SortDirection.Desc;

    private BookSortCriteria(BookSortField field, SortDirection direction)
    {
        Field = field;
        Direction = direction;
    }

    public static BookSortCriteria Create(BookSortField field, SortDirection direction)
    {
        InputGuard.EnsureDefinedEnumValue(field, nameof(field));
        InputGuard.EnsureDefinedEnumValue(direction, nameof(direction));

        return new BookSortCriteria(field, direction);
    }
}
