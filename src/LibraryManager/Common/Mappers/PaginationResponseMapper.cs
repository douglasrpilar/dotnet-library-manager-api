using System;
using System.Linq;
using LibraryManager.Common.Constants;
using LibraryManager.Common.Dtos.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;

namespace LibraryManager.Common.Mappers;

public static class PaginationResponseMapper
{
    public static PaginationMeta ToMeta(int page, int pageSize, int totalItems)
    {
        int totalPages = CalculateTotalPages(totalItems, pageSize);

        return new PaginationMeta
        {
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            HasNextPage = page < totalPages,
            HasPreviousPage = page > 1
        };
    }

    public static PaginationLinks ToLinks(
        string basePath,
        IQueryCollection currentQuery,
        int page,
        int pageSize,
        int totalItems)
    {
        int totalPages = CalculateTotalPages(totalItems, pageSize);

        return new PaginationLinks
        {
            Self = BuildPageLink(basePath, currentQuery, page, pageSize),
            First = BuildPageLink(basePath, currentQuery, 1, pageSize),
            Last = BuildPageLink(basePath, currentQuery, totalPages, pageSize),
            Next = page < totalPages
                ? BuildPageLink(basePath, currentQuery, page + 1, pageSize)
                : null,
            Prev = page > 1
                ? BuildPageLink(basePath, currentQuery, page - 1, pageSize)
                : null
        };
    }

    private static int CalculateTotalPages(int totalItems, int pageSize)
    {
        return totalItems <= 0
            ? PaginationDefaults.MinPage
            : ((totalItems - 1) / pageSize) + 1;
    }

    private static string BuildPageLink(
        string basePath,
        IQueryCollection currentQuery,
        int page,
        int pageSize)
    {
        var query = currentQuery.ToDictionary(
            item => item.Key,
            item => item.Value);

        query["page"] = page.ToString();
        query["pageSize"] = pageSize.ToString();

        return QueryHelpers.AddQueryString(basePath, query);
    }
}
