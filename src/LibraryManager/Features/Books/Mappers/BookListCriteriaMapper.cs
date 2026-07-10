using LibraryManager.Common.Criteria;
using LibraryManager.Features.Books.Criteria;
using LibraryManager.Features.Books.Dtos.Requests;

namespace LibraryManager.Features.Books.Mappers;

public static class BookListCriteriaMapper
{
    public static BookListCriteria ToCriteria(BookListQuery query)
    {
        var bookFilterCriteriaInput = new BookFilterCriteriaInput
        {
            Author = query.Author,
            Title = query.Title,
            Genres = query.Genres,
            MinPrice = query.MinPrice,
            MaxPrice = query.MaxPrice,
            MinStock = query.MinStock,
            MaxStock = query.MaxStock,
            CreatedAfter = query.CreatedAfter,
            CreatedBefore = query.CreatedBefore,
            UpdatedAfter = query.UpdatedAfter,
            UpdatedBefore = query.UpdatedBefore
        };

        BookFilterCriteria? bookFilterCriteria = bookFilterCriteriaInput.HasAnyFilter()
            ? BookFilterCriteria.Create(bookFilterCriteriaInput)
            : null;

        var paginationCriteria = PaginationCriteria.Create(query.Page, query.PageSize);

        var sortCriteria = new BookSortCriteria
        {
            Field = query.SortField,
            Direction = query.SortDirection
        };

        return new BookListCriteria
        {
            Filter = bookFilterCriteria,
            Sort = sortCriteria,
            Pagination = paginationCriteria
        };
    }
}
