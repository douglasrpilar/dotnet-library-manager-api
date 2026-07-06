using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManager.Features.Books.Criteria;
using LibraryManager.Features.Books.Dtos.Requests;
using LibraryManager.Features.Books.Models;
using LibraryManager.Features.Books.Querying;
using LibraryManager.Features.Books.Repositories;

namespace LibraryManager.Features.Books.Services;

public class BookService
{
    private readonly BookRepository _bookRepository;

    private readonly BookQueryProcessor _bookQueryProcessor;

    public BookService(BookRepository bookRepository, BookQueryProcessor bookQueryProcessor)
    {
        _bookRepository = bookRepository;
        _bookQueryProcessor = bookQueryProcessor;
    }

    public List<Book> List(BookListQuery query)
    {
        var criteria = ToCriteria(query);
        var books = _bookRepository.Query();

        return _bookQueryProcessor
            .Apply(books, criteria.Filter, criteria.Sort)
            .ToList();
    }

    public Book? GetById(Guid id) => _bookRepository.GetById(id);

    private static BookListCriteria ToCriteria(BookListQuery query)
    {
        return new BookListCriteria
        {
            Filter = new BookFilterCriteria
            {
                Genres = query.Filter.Genres,
                Author = query.Filter.Author,
                Title = query.Filter.Title,
                MinPrice = query.Filter.MinPrice,
                MaxPrice = query.Filter.MaxPrice,
                MinStock = query.Filter.MinStock,
                MaxStock = query.Filter.MaxStock,
                CreatedAfter = query.Filter.CreatedAfter,
                CreatedBefore = query.Filter.CreatedBefore,
                UpdatedAfter = query.Filter.UpdatedAfter,
                UpdatedBefore = query.Filter.UpdatedBefore
            },
            Sort = new BookSortCriteria
            {
                Field = query.Sort.Field,
                Direction = query.Sort.Direction
            }
        };
    }
}
