using LibraryManager.Features.Books.Models;

namespace LibraryManager.Features.Books.Repositories;

public abstract record class BookWriteResult
{
    private BookWriteResult()
    {
    }

    public static BookWriteResult NotFound()
    {
        return new NotFoundResult();
    }

    public static BookWriteResult Conflict(BookUniquenessKey conflictKey)
    {
        return new ConflictResult(conflictKey);
    }

    public static BookWriteResult Succeeded(BookSnapshot snapshot)
    {
        return new SucceededResult(snapshot);
    }

    public sealed record class SucceededResult(BookSnapshot Snapshot) : BookWriteResult
    {
    }

    public sealed record class NotFoundResult : BookWriteResult
    {
    }

    public sealed record class ConflictResult(BookUniquenessKey ConflictKey) : BookWriteResult
    {
    }
}
