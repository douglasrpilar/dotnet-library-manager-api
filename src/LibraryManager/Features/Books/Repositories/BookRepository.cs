using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManager.Features.Books.Models;
using LibraryManager.Features.Books.Seeders;

namespace LibraryManager.Features.Books.Repositories;

public class BookRepository
{
    private readonly List<Book> _books = BookSeeder.Generate(500);

    public IEnumerable<Book> Query() => _books.AsEnumerable();

    public Book? GetById(Guid id) => _books.FirstOrDefault(book => book.Id == id);

    public void Add(Book book) => _books.Add(book);

    public bool Delete(Book book) => _books.Remove(book);

    public bool ExistsByTitleAndAuthor(string title, string author, Guid? id = null) =>
        _books.Any(book =>
            book.Title == title &&
            book.Author == author &&
            (id is null || book.Id != id));
}
