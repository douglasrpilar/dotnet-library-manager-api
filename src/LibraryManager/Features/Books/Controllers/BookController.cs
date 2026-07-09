using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LibraryManager.Common.Controllers;
using LibraryManager.Features.Books.Dtos.Requests;
using LibraryManager.Features.Books.Models;
using LibraryManager.Features.Books.Services;
using LibraryManager.Features.Books.Dtos.Responses;
using LibraryManager.Common.Dtos.Responses;
using System.Linq;
using LibraryManager.Features.Books.Mappers;
using LibraryManager.Common.Mappers;
using LibraryManager.Features.Books.Querying;

namespace LibraryManager.Features.Books.Controllers;

public class BookController : ApiControllerBase
{

    private readonly BookService _bookService;

    public BookController(BookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResourceCollectionResponse<BookAttributesResponse>), StatusCodes.Status200OK)]
    public IActionResult List([FromQuery] BookListQuery query)
    {
        BookListQueryResult result = _bookService.List(query);

        var resourceCollection = new ResourceCollectionResponse<BookAttributesResponse>
        {
            Data = result.Items.Select(BookResponseMapper.ToResource).ToList(),
            Meta = PaginationResponseMapper.ToMeta(
                query.Page,
                query.PageSize,
                result.TotalItems),
            Links = PaginationResponseMapper.ToLinks(
                Request.Path.Value ?? string.Empty,
                query.Page,
                query.PageSize,
                result.TotalItems),
        };

        return Ok(resourceCollection);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ResourceObject<BookAttributesResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(Guid id)
    {
        var book = _bookService.GetById(id);

        if (book is null)
        {
            return NotFound();
        }

        var resource = BookResponseMapper.ToResource(book);

        return Ok(resource);
    }
}
