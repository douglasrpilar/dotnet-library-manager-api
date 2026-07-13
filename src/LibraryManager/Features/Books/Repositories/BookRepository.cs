using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using LibraryManager.Features.Books.Mappers;
using LibraryManager.Features.Books.Models;
using LibraryManager.Features.Books.Seeders;

namespace LibraryManager.Features.Books.Repositories;

public class BookRepository
{
    private const int InitialBookCount = 1_000;
    private readonly Lock _lock = new();
    private readonly List<Book> _books = BookSeeder.Generate(InitialBookCount);

    public IReadOnlyList<BookSnapshot> Query()
    {
        lock (_lock)
        {
            return _books
                .Select(BookSnapshotMapper.ToSnapshot)
                .ToList();
        }
    }

    public BookSnapshot? GetById(Guid id)
    {
        lock (_lock)
        {
            return _books.FirstOrDefault(book => book.Id == id) is Book book
                ? BookSnapshotMapper.ToSnapshot(book)
                : null;
        }
    }

    public BookWriteResult AddIfNoConflict(
        Book book,
        BookUniquenessKey conflictKey,
        Func<Book, BookUniquenessKey, bool> conflictsWithExistingBook)
    {
        lock (_lock)
        {
            if (_books.Any(existingBook => conflictsWithExistingBook(existingBook, conflictKey)))
            {
                return BookWriteResult.Conflict(conflictKey);
            }

            _books.Add(book);

            return BookWriteResult.Succeeded(BookSnapshotMapper.ToSnapshot(book));
        }
    }

    public BookWriteResult UpdateByIdIfNoConflict(
        Guid id,
        Func<Book, BookUniquenessKey> getConflictKey,
        Func<Book, BookUniquenessKey, bool> conflictsWithExistingBook,
        Action<Book> update)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(book => book.Id == id);

            if (book is null)
            {
                return BookWriteResult.NotFound();
            }

            BookUniquenessKey conflictKey = getConflictKey(book);

            if (_books.Any(existingBook =>
                existingBook.Id != id &&
                conflictsWithExistingBook(existingBook, conflictKey)))
            {
                return BookWriteResult.Conflict(conflictKey);
            }

            update(book);

            return BookWriteResult.Succeeded(BookSnapshotMapper.ToSnapshot(book));
        }
    }

    public bool DeleteById(Guid id)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(book => book.Id == id);

            if (book is null)
            {
                return false;
            }

            return _books.Remove(book);
        }
    }
}
