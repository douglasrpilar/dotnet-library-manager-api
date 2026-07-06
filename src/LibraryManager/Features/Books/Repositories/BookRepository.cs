using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManager.Features.Books.Criteria;
using LibraryManager.Features.Books.Models;
using LibraryManager.Features.Books.Querying;
using LibraryManager.Features.Books.Seeders;

namespace LibraryManager.Features.Books.Repositories;

public class BookRepository
{
    private readonly List<Book> _books = BookSeeder.Generate(500);

    public List<Book> GetAll() => _books;

    public IEnumerable<Book> Query() => _books.AsEnumerable();

    public Book? GetById(Guid id) => FindOne(b => b.Id == id);

    private int FindIndex(Predicate<Book> predicate) => _books.FindIndex(predicate);

    private Book? FindOne(Func<Book, bool> predicate) => _books.FirstOrDefault(predicate);

    private List<Book> FindMany(Func<Book, bool> predicate) => _books.Where(predicate).ToList();


}
