using System;
using System.ComponentModel.DataAnnotations;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Dtos.Requests;

public sealed record class BookFilterOptions
{
    public BookGenre[]? Genres { get; init; }

    [StringLength(120)]
    public string? Author { get; init; }

    [StringLength(120)]
    public string? Title { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? MinPrice { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? MaxPrice { get; init; }

    [Range(0, int.MaxValue)]
    public int? MinStock { get; init; }

    [Range(0, int.MaxValue)]
    public int? MaxStock { get; init; }

    public DateTimeOffset? CreatedAfter { get; init; }
    public DateTimeOffset? CreatedBefore { get; init; }

    public DateTimeOffset? UpdatedAfter { get; init; }
    public DateTimeOffset? UpdatedBefore { get; init; }
}
