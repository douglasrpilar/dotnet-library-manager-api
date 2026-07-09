using System;
using LibraryManager.Common.Constants;

namespace LibraryManager.Common.Criteria;

public sealed record class PaginationCriteria
{
    public int Page { get; }
    public int PageSize { get; }

    private PaginationCriteria(int page, int pageSize)
    {
        Page = page;
        PageSize = pageSize;
    }

    public static PaginationCriteria Create(
        int page = PaginationDefaults.DefaultPage,
        int pageSize = PaginationDefaults.DefaultPageSize)
    {
        if (page < PaginationDefaults.MinPage)
        {
            throw new ArgumentOutOfRangeException(
                nameof(page),
                $"Page must be greater than or equal to {PaginationDefaults.MinPage}.");
        }

        if (pageSize is < PaginationDefaults.MinPageSize or > PaginationDefaults.MaxPageSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageSize),
                $"PageSize must be between {PaginationDefaults.MinPageSize} and {PaginationDefaults.MaxPageSize}.");
        }

        return new PaginationCriteria(page, pageSize);
    }
}
