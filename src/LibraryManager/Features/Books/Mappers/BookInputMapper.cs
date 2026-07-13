using LibraryManager.Features.Books.Dtos.Requests;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Mappers;

public static class BookInputMapper
{
    public static BookFullInput ToFullInput(BookFullRequest body)
    {
        return new BookFullInput
        {
            Author = body.Author,
            Title = body.Title,
            Genre = body.Genre,
            Price = body.Price,
            Stock = body.Stock
        };
    }

    public static BookPartialInput ToPartialInput(BookPartialRequest body)
    {
        return new BookPartialInput
        {
            Author = body.Author,
            Title = body.Title,
            Genre = body.Genre,
            Price = body.Price,
            Stock = body.Stock
        };
    }
}
