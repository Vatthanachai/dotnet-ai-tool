namespace Aiyara.Database.Execution.Models;

public sealed record PagedQueryResult
{
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows { get; init; } = [];
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public long? TotalRowCount { get; init; }
    public bool HasMorePages { get; init; }
}