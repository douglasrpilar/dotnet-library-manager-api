using LibraryManager.Common.Constants;
using LibraryManager.Common.Validation;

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
        InputGuard.EnsureNumberWithinRange(
            page,
            PaginationDefaults.MinPage,
            int.MaxValue,
            nameof(page));

        InputGuard.EnsureNumberWithinRange(
            pageSize,
            PaginationDefaults.MinPageSize,
            PaginationDefaults.MaxPageSize,
            nameof(pageSize));

        return new PaginationCriteria(page, pageSize);
    }
}
