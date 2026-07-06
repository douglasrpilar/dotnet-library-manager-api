using System;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Criteria;

public sealed record class BookFilterCriteria
{
    public BookGenre[]? Genres { get; init; }

    public string? Author { get; init; }
    public string? Title { get; init; }

    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }

    public int? MinStock { get; init; }
    public int? MaxStock { get; init; }

    public DateTimeOffset? CreatedAfter { get; init; }
    public DateTimeOffset? CreatedBefore { get; init; }

    public DateTimeOffset? UpdatedAfter { get; init; }
    public DateTimeOffset? UpdatedBefore { get; init; }
}
