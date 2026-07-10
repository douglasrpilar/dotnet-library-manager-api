using System;
using LibraryManager.Common.Dtos.Responses;

namespace LibraryManager.Common.Mappers;

public static class PaginationResponseMapper
{
    public static PaginationMeta ToMeta(int page, int pageSize, int totalItems)
    {
        var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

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

    public static PaginationLinks ToLinks(string basePath, int page, int pageSize, int totalItems)
    {
        int totalPages = CalculateTotalPages(totalItems, pageSize);

        return new PaginationLinks
        {
            Self = $"{basePath}?page={page}&pageSize={pageSize}",
            First = $"{basePath}?page=1&pageSize={pageSize}",
            Last = $"{basePath}?page={totalPages}&pageSize={pageSize}",
            Next = page < totalPages ? $"{basePath}?page={page + 1}&pageSize={pageSize}" : null,
            Prev = page > 1 ? $"{basePath}?page={page - 1}&pageSize={pageSize}" : null
        };
    }

    private static int CalculateTotalPages(int totalItems, int pageSize)
    {
        return totalItems == 0
            ? 1
            : ((totalItems - 1) / pageSize) + 1;
    }
}
