using System;
using LibraryManager.Common.Exceptions;
using LibraryManager.Features.Books.Criteria;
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

    public BookListQueryResult List(BookListCriteria criteria)
    {
        var books = _bookRepository.Query();

        return _bookListQueryProcessor.Process(books, criteria);
    }

    public BookSnapshot? GetById(Guid id) => _bookRepository.GetById(id);

    public BookSnapshot Create(BookFullInput input)
    {
        BookFullWriteInput writeInput = BookFullWriteInput.Create(input);
        Book book = Book.Create(writeInput);

        BookWriteResult result = _bookRepository.AddIfNoConflict(
            book,
            writeInput.UniquenessKey,
            (existingBook, key) => existingBook.MatchesUniquenessKey(key));

        return ResolveWriteResult(result)
            ?? throw new InvalidOperationException("Book creation did not return a snapshot.");
    }

    public BookSnapshot? UpdateById(Guid id, BookFullInput input)
    {
        BookFullWriteInput writeInput = BookFullWriteInput.Create(input);

        BookWriteResult result = _bookRepository.UpdateByIdIfNoConflict(
            id,
            _ => writeInput.UniquenessKey,
            (existingBook, key) => existingBook.MatchesUniquenessKey(key),
            book => book.Update(writeInput));

        return ResolveWriteResult(result);
    }

    public BookSnapshot? UpdatePartiallyById(Guid id, BookPartialInput input)
    {
        BookPartialWriteInput writeInput = BookPartialWriteInput.Create(input);

        BookWriteResult result = _bookRepository.UpdateByIdIfNoConflict(
            id,
            book => book.GetUniquenessKey(writeInput),
            (existingBook, key) => existingBook.MatchesUniquenessKey(key),
            book => book.UpdatePartially(writeInput));

        return ResolveWriteResult(result);
    }

    public bool DeleteById(Guid id)
    {
        return _bookRepository.DeleteById(id);
    }

    private static BookSnapshot? ResolveWriteResult(BookWriteResult result)
    {
        return result switch
        {
            BookWriteResult.SucceededResult succeeded => succeeded.Snapshot,
            BookWriteResult.NotFoundResult => null,
            BookWriteResult.ConflictResult conflict =>
                throw new ResourceConflictException(
                    $"A book with title '{conflict.ConflictKey.Title}' and author '{conflict.ConflictKey.Author}' already exists."),
            _ => throw new InvalidOperationException(
                $"Unsupported book write result: {result.GetType().Name}.")
        };
    }
}
