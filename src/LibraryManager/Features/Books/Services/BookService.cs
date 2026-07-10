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

    public Book? GetById(Guid id) => _bookRepository.GetById(id);

    public Book Create(BookCreateInput input)
    {
        EnsureBookIsUnique(input.Title, input.Author);

        Book book = Book.Create(input);
        _bookRepository.Add(book);

        return book;
    }

    public Book? UpdateById(Guid id, BookUpdateInput input)
    {
        var book = _bookRepository.GetById(id);

        if (book is null)
        {
            return null;
        }

        EnsureBookIsUnique(input.Title, input.Author, id);

        book.Update(input);

        return book;
    }

    public Book? PatchById(Guid id, BookPatchInput input)
    {
        var book = _bookRepository.GetById(id);

        if (book is null)
        {
            return null;
        }

        string title = input.Title ?? book.Title;
        string author = input.Author ?? book.Author;

        EnsureBookIsUnique(title, author, id);

        book.ApplyPatch(input);

        return book;
    }

    public bool DeleteById(Guid id)
    {
        var book = _bookRepository.GetById(id);

        if (book is null)
        {
            return false;
        }

        _bookRepository.Delete(book);

        return true;
    }

    private void EnsureBookIsUnique(string title, string author, Guid? id = null)
    {
        if (_bookRepository.ExistsByTitleAndAuthor(title, author, id))
        {
            throw new ResourceConflictException(
                $"A book with title '{title}' and author '{author}' already exists.");
        }
    }
}
