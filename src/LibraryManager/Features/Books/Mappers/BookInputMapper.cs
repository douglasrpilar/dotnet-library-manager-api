using LibraryManager.Features.Books.Dtos.Requests;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Mappers;

public static class BookInputMapper
{
    public static BookCreateInput ToCreateInput(BookCreateRequest body)
    {
        return new BookCreateInput
        {
            Author = body.Author,
            Title = body.Title,
            Genre = body.Genre,
            Price = body.Price,
            Stock = body.Stock
        };
    }

    public static BookUpdateInput ToUpdateInput(BookUpdateRequest body)
    {
        return new BookUpdateInput
        {
            Author = body.Author,
            Title = body.Title,
            Genre = body.Genre,
            Price = body.Price,
            Stock = body.Stock
        };
    }

    public static BookPatchInput ToPatchInput(BookPatchRequest body)
    {
        return new BookPatchInput
        {
            Author = body.Author,
            Title = body.Title,
            Genre = body.Genre,
            Price = body.Price,
            Stock = body.Stock
        };
    }
}
