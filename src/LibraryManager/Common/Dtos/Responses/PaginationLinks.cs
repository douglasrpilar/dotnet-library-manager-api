namespace LibraryManager.Common.Dtos.Responses;

public sealed record class PaginationLinks
{
    public required string Self { get; init; }
    public required string First { get; init; }
    public required string Last { get; init; }
    public string? Next { get; init; }
    public string? Prev { get; init; }
}
