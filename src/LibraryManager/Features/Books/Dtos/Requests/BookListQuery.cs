using System;
using System.ComponentModel.DataAnnotations;
using LibraryManager.Common.Constants;
using LibraryManager.Common.Sorting;
using LibraryManager.Features.Books.Constants;
using LibraryManager.Features.Books.Models;
using LibraryManager.Features.Books.Sorting;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManager.Features.Books.Dtos.Requests;

public sealed record class BookListQuery
{
    // Filters.
    [FromQuery(Name = "title")]
    [StringLength(BookValidationRules.TextMaxLength)]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string? Title { get; init; }

    [FromQuery(Name = "author")]
    [StringLength(BookValidationRules.TextMaxLength)]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string? Author { get; init; }

    [FromQuery(Name = "genres")]
    public BookGenre[]? Genres { get; init; }

    [FromQuery(Name = "minPrice")]
    [Range(typeof(decimal), "0", BookValidationRules.MaxDecimalValue)]
    public decimal? MinPrice { get; init; }

    [FromQuery(Name = "maxPrice")]
    [Range(typeof(decimal), "0", BookValidationRules.MaxDecimalValue)]
    public decimal? MaxPrice { get; init; }

    [FromQuery(Name = "minStock")]
    [Range(0, int.MaxValue)]
    public int? MinStock { get; init; }

    [FromQuery(Name = "maxStock")]
    [Range(0, int.MaxValue)]
    public int? MaxStock { get; init; }

    [FromQuery(Name = "createdAfter")]
    public DateTimeOffset? CreatedAfter { get; init; }

    [FromQuery(Name = "createdBefore")]
    public DateTimeOffset? CreatedBefore { get; init; }

    [FromQuery(Name = "updatedAfter")]
    public DateTimeOffset? UpdatedAfter { get; init; }

    [FromQuery(Name = "updatedBefore")]
    public DateTimeOffset? UpdatedBefore { get; init; }

    // Sort.
    [FromQuery(Name = "sortField")]
    public BookSortField SortField { get; init; } = BookSortField.CreatedAt;

    [FromQuery(Name = "sortDirection")]
    public SortDirection SortDirection { get; init; } = SortDirection.Desc;

    // Pagination.
    [FromQuery(Name = "page")]
    [Range(PaginationDefaults.MinPage, int.MaxValue)]
    public int Page { get; init; } = PaginationDefaults.DefaultPage;

    [FromQuery(Name = "pageSize")]
    [Range(PaginationDefaults.MinPageSize, PaginationDefaults.MaxPageSize)]
    public int PageSize { get; init; } = PaginationDefaults.DefaultPageSize;
}
