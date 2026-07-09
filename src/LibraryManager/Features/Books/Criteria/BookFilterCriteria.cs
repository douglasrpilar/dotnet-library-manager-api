using System;
using LibraryManager.Common.Normalization;
using LibraryManager.Common.Validation;
using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Criteria;

public sealed record class BookFilterCriteria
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

    private BookFilterCriteria()
    {
    }

    public static BookFilterCriteria Create(BookFilterCriteriaInput input)
    {
        EnsureValidInput(input);

        return new BookFilterCriteria
        {
            Title = InputNormalizer.Normalize(input.Title),
            Author = InputNormalizer.Normalize(input.Author),
            Genres = InputNormalizer.Normalize(input.Genres),
            MinPrice = input.MinPrice,
            MaxPrice = input.MaxPrice,
            MinStock = input.MinStock,
            MaxStock = input.MaxStock,
            CreatedAfter = input.CreatedAfter,
            CreatedBefore = input.CreatedBefore,
            UpdatedAfter = input.UpdatedAfter,
            UpdatedBefore = input.UpdatedBefore
        };
    }

    private static void EnsureValidInput(BookFilterCriteriaInput input)
    {
        InputGuard.EnsureNotBlank(input.Title, nameof(input.Title));
        InputGuard.EnsureNotBlank(input.Author, nameof(input.Author));
        InputGuard.EnsureNonNegative(input.MinPrice, nameof(input.MinPrice));
        InputGuard.EnsureNonNegative(input.MaxPrice, nameof(input.MaxPrice));

        InputGuard.EnsureValidRange(
            input.MinPrice,
            input.MaxPrice,
            nameof(input.MinPrice),
            nameof(input.MaxPrice));

        InputGuard.EnsureNonNegative(input.MinStock, nameof(input.MinStock));
        InputGuard.EnsureNonNegative(input.MaxStock, nameof(input.MaxStock));

        InputGuard.EnsureValidRange(
            input.MinStock,
            input.MaxStock,
            nameof(input.MinStock),
            nameof(input.MaxStock));

        InputGuard.EnsureValidRange(
            input.CreatedAfter,
            input.CreatedBefore,
            nameof(input.CreatedAfter),
            nameof(input.CreatedBefore));

        InputGuard.EnsureValidRange(
            input.UpdatedAfter,
            input.UpdatedBefore,
            nameof(input.UpdatedAfter),
            nameof(input.UpdatedBefore));
    }
}
