using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManager.Common.Criteria;
using LibraryManager.Common.Sorting;
using LibraryManager.Features.Books.Criteria;
using LibraryManager.Features.Books.Models;
using LibraryManager.Features.Books.Sorting;

namespace LibraryManager.Features.Books.Querying;

public class BookListQueryProcessor
{
    public BookListQueryResult Process(
        IEnumerable<BookSnapshot> books,
        BookListCriteria criteria)
    {
        if (criteria.Filter is not null)
        {
            books = ApplyFilterCriteria(books, criteria.Filter);
        }

        int totalItems = books.Count();

        books = ApplySortCriteria(books, criteria.Sort);

        if (criteria.Pagination is not null)
        {
            books = ApplyPaginationCriteria(books, criteria.Pagination);
        }

        return new BookListQueryResult(books.ToList(), totalItems);
    }

    private static IEnumerable<BookSnapshot> ApplyFilterCriteria(
        IEnumerable<BookSnapshot> books,
        BookFilterCriteria filter)
    {
        if (filter.Author?.Trim() is { Length: > 0 } author)
        {
            books = books.Where(book =>
                book.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.Title?.Trim() is { Length: > 0 } title)
        {
            books = books.Where(book =>
                book.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.Genres is { Length: > 0 })
        {
            books = books.Where(book => filter.Genres.Contains(book.Genre));
        }

        if (filter.MinPrice is decimal minPrice)
        {
            books = books.Where(book => book.Price >= minPrice);
        }

        if (filter.MaxPrice is decimal maxPrice)
        {
            books = books.Where(book => book.Price <= maxPrice);
        }

        if (filter.MinStock is int minStock)
        {
            books = books.Where(book => book.Stock >= minStock);
        }

        if (filter.MaxStock is int maxStock)
        {
            books = books.Where(book => book.Stock <= maxStock);
        }

        if (filter.CreatedAfter is DateTimeOffset createdAfter)
        {
            books = books.Where(book => book.CreatedAt >= createdAfter);
        }

        if (filter.CreatedBefore is DateTimeOffset createdBefore)
        {
            books = books.Where(book => book.CreatedAt <= createdBefore);
        }

        if (filter.UpdatedAfter is DateTimeOffset updatedAfter)
        {
            books = books.Where(book => book.UpdatedAt >= updatedAfter);
        }

        if (filter.UpdatedBefore is DateTimeOffset updatedBefore)
        {
            books = books.Where(book => book.UpdatedAt <= updatedBefore);
        }

        return books;
    }

    private static IEnumerable<BookSnapshot> ApplySortCriteria(
        IEnumerable<BookSnapshot> books,
        BookSortCriteria sort)
    {
        return sort.Field switch
        {
            BookSortField.Title => OrderByDirection(books, sort.Direction, book => book.Title),
            BookSortField.Author => OrderByDirection(books, sort.Direction, book => book.Author),
            BookSortField.Genre => OrderByDirection(books, sort.Direction, book => book.Genre.ToString()),
            BookSortField.Price => OrderByDirection(books, sort.Direction, book => book.Price),
            BookSortField.Stock => OrderByDirection(books, sort.Direction, book => book.Stock),
            BookSortField.CreatedAt => OrderByDirection(books, sort.Direction, book => book.CreatedAt),
            BookSortField.UpdatedAt => OrderByDirection(books, sort.Direction, book => book.UpdatedAt),
            _ => throw new InvalidOperationException($"Unsupported book sort field: {sort.Field}.")
        };
    }

    private static IEnumerable<BookSnapshot> ApplyPaginationCriteria(
        IEnumerable<BookSnapshot> books,
        PaginationCriteria pagination)
    {
        int offset = (pagination.Page - 1) * pagination.PageSize;

        return books
            .Skip(offset)
            .Take(pagination.PageSize);
    }

    private static IOrderedEnumerable<BookSnapshot> OrderByDirection<TKey>(
        IEnumerable<BookSnapshot> books,
        SortDirection direction,
        Func<BookSnapshot, TKey> keySelector)
    {
        return direction switch
        {
            SortDirection.Asc => books.OrderBy(keySelector),
            SortDirection.Desc => books.OrderByDescending(keySelector),
            _ => throw new InvalidOperationException($"Unsupported sort direction: {direction}.")
        };
    }
}
