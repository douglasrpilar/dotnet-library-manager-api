using System;

namespace LibraryManager.Common.Dtos.Responses;

public sealed record class ResourceObject<T>
{
    public required string Type { get; init; }
    public required Guid Id { get; init; }
    public required T Attributes { get; init; }
}
