using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManager.Common.Criteria;
using LibraryManager.Features.Books.Criteria;
using LibraryManager.Features.Books.Dtos.Requests;
using LibraryManager.Features.Books.Models;
using LibraryManager.Features.Books.Querying;
using LibraryManager.Features.Books.Repositories;

namespace LibraryManager.Features.Books.Services;

public class BookService
{
    private readonly BookRepository _bookRepository;

    private readonly BookListQueryProcessor _bookListQueryProcessor;

    public BookService(BookRepository bookRepository, BookListQueryProcessor bookListQueryProcessor)
    {
        _bookRepository = bookRepository;
        _bookListQueryProcessor = bookListQueryProcessor;
    }

    public BookListQueryResult List(BookListQuery query)
    {
        var criteria = ToCriteria(query);
        var books = _bookRepository.Query();

        return _bookListQueryProcessor.Process(books, criteria);
    }

    public Book? GetById(Guid id) => _bookRepository.GetById(id);

    private static BookListCriteria ToCriteria(BookListQuery query)
    {
        var bookFilterCriteriaInput = new BookFilterCriteriaInput
        {
            Genres = query.Genres,
            Author = query.Author,
            Title = query.Title,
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
