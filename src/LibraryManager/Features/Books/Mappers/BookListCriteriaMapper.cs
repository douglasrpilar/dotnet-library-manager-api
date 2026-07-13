using LibraryManager.Common.Criteria;
using LibraryManager.Features.Books.Criteria;
using LibraryManager.Features.Books.Dtos.Requests;

namespace LibraryManager.Features.Books.Mappers;

public static class BookListCriteriaMapper
{
    public static BookListCriteria ToCriteria(BookListQuery query)
    {
        var filterInput = new BookFilterCriteriaInput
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

        var filter = filterInput.HasAnyFilter()
            ? BookFilterCriteria.Create(filterInput)
            : null;

        return new BookListCriteria
        {
            Filter = filter,
            Sort = BookSortCriteria.Create(query.SortField, query.SortDirection),
            Pagination = PaginationCriteria.Create(query.Page, query.PageSize)
        };
    }
}
