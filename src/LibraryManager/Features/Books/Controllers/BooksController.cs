using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LibraryManager.Common.Controllers;
using LibraryManager.Common.Dtos.Responses;
using LibraryManager.Common.Mappers;
using LibraryManager.Features.Books.Criteria;
using LibraryManager.Features.Books.Dtos.Requests;
using LibraryManager.Features.Books.Dtos.Responses;
using LibraryManager.Features.Books.Mappers;
using LibraryManager.Features.Books.Querying;
using LibraryManager.Features.Books.Services;

namespace LibraryManager.Features.Books.Controllers;

public class BooksController : ApiControllerBase
{
    private readonly BookService _bookService;

    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResourceCollectionResponse<BookAttributesResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public IActionResult List([FromQuery] BookListQuery query)
    {
        BookListCriteria criteria = BookListCriteriaMapper.ToCriteria(query);
        BookListQueryResult result = _bookService.List(criteria);

        var resourceCollection = new ResourceCollectionResponse<BookAttributesResponse>
        {
            Data = result.Items.Select(BookResponseMapper.ToResource).ToList(),
            Meta = PaginationResponseMapper.ToMeta(
                query.Page,
                query.PageSize,
                result.TotalItems),
            Links = PaginationResponseMapper.ToLinks(
                Request.Path.Value ?? string.Empty,
                Request.Query,
                query.Page,
                query.PageSize,
                result.TotalItems),
        };

        return Ok(resourceCollection);
    }

    [HttpGet]
    [Route("{id:guid}")]
    [ProducesResponseType(typeof(ResourceObject<BookAttributesResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById([FromRoute] Guid id)
    {
        var book = _bookService.GetById(id);

        if (book is null)
        {
            return NotFound();
        }

        var resource = BookResponseMapper.ToResource(book);

        return Ok(resource);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResourceObject<BookAttributesResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Create([FromBody] BookFullRequest body)
    {
        var input = BookInputMapper.ToFullInput(body);
        var book = _bookService.Create(input);
        var resource = BookResponseMapper.ToResource(book);

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, resource);
    }

    [HttpPut]
    [Route("{id:guid}")]
    [ProducesResponseType(typeof(ResourceObject<BookAttributesResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult UpdateById([FromRoute] Guid id, [FromBody] BookFullRequest body)
    {
        var input = BookInputMapper.ToFullInput(body);
        var book = _bookService.UpdateById(id, input);

        if (book is null)
        {
            return NotFound();
        }

        var resource = BookResponseMapper.ToResource(book);

        return Ok(resource);
    }

    [HttpPatch]
    [Route("{id:guid}")]
    [ProducesResponseType(typeof(ResourceObject<BookAttributesResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult PatchById([FromRoute] Guid id, [FromBody] BookPartialRequest body)
    {
        var input = BookInputMapper.ToPartialInput(body);
        var book = _bookService.UpdatePartiallyById(id, input);

        if (book is null)
        {
            return NotFound();
        }

        var resource = BookResponseMapper.ToResource(book);

        return Ok(resource);
    }

    [HttpDelete]
    [Route("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteById([FromRoute] Guid id)
    {
        if (!_bookService.DeleteById(id))
        {
            return NotFound();
        }

        return NoContent();
    }
}
