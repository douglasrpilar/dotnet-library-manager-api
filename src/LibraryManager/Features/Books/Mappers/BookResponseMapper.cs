using LibraryManager.Common.Dtos.Responses;
using LibraryManager.Features.Books.Dtos.Responses;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Mappers;

public static class BookResponseMapper
{
    public static ResourceObject<BookAttributesResponse> ToResource(BookSnapshot book)
    {
        return new ResourceObject<BookAttributesResponse>
        {
            Type = "book",
            Id = book.Id,
            Attributes = new BookAttributesResponse
            {
                Title = book.Title,
                Author = book.Author,
                Genre = new BookGenreResponse
                {
                    Id = (int)book.Genre,
                    Name = book.Genre.ToString()
                },
                Price = book.Price,
                Stock = book.Stock,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            }
        };
    }
}
