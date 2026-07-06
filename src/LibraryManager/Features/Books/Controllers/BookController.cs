using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using LibraryManager.Common.Controllers;
using LibraryManager.Features.Books.Dtos.Requests;
using LibraryManager.Features.Books.Models;
using LibraryManager.Features.Books.Services;

namespace LibraryManager.Features.Books.Controllers;

public class BookController : ApiControllerBase
{

    private readonly BookService _bookService;
    private readonly ILogger<BookController> _logger;

    public BookController(BookService bookService, ILogger<BookController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Book>), StatusCodes.Status200OK)]
    public IActionResult List([FromQuery] BookListQuery query)
    {
        /*_logger.LogInformation(
            "Book list query: {Query}",
            JsonSerializer.Serialize(query, new JsonSerializerOptions
            {
                WriteIndented = true
            }));

        var receivedQueryParams = Request.Query
            .ToDictionary(
                parameter => parameter.Key,
                parameter => parameter.Value.ToArray());

        _logger.LogInformation("Received query params: {@QueryParams}", receivedQueryParams);*/

        var books = _bookService.List(query);
        return Ok(books);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetById(Guid id)
    {
        var book = _bookService.GetById(id);

        if (book is null)
        {
            return NotFound();
        }

        return Ok(book);
    }
}
