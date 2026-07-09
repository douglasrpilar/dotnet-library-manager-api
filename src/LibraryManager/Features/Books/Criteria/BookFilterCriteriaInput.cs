using System;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Criteria;

public sealed record class BookFilterCriteriaInput
{
    public string? Title { get; init; }
    public string? Author { get; init; }

    public BookGenre[]? Genres { get; init; }

    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }

    public int? MinStock { get; init; }
    public int? MaxStock { get; init; }

    public DateTimeOffset? CreatedAfter { get; init; }
    public DateTimeOffset? CreatedBefore { get; init; }

    public DateTimeOffset? UpdatedAfter { get; init; }
    public DateTimeOffset? UpdatedBefore { get; init; }

    public bool HasAnyFilter()
    {
        return Title is not null
            || Author is not null
            || Genres is { Length: > 0 }
            || MinPrice is not null
            || MaxPrice is not null
            || MinStock is not null
            || MaxStock is not null
            || CreatedAfter is not null
            || CreatedBefore is not null
            || UpdatedAfter is not null
            || UpdatedBefore is not null;
    }
}
