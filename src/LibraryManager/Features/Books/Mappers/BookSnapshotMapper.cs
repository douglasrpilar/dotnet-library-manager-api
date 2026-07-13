using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Mappers;

public static class BookSnapshotMapper
{
    public static BookSnapshot ToSnapshot(Book book)
    {
        return new BookSnapshot
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            Price = book.Price,
            Stock = book.Stock,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt
        };
    }
}
