using System.Collections.Generic;

namespace LibraryManager.Common.Dtos.Responses;

public sealed record class ResourceCollectionResponse<T>
{
    public required IReadOnlyList<ResourceObject<T>> Data { get; init; }
    public required PaginationMeta Meta { get; init; }
    public required PaginationLinks Links { get; init; }
}
