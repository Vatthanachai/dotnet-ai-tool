using Aiyara.Database.Execution.Models;

namespace Aiyara.Database.Execution;

public sealed record QueryExecutionRequest
{
    public required string ConnectionName { get; init; }
    public required string StatementText { get; init; }
    public required QueryOperationType OperationType { get; init; }
    public ConsentStatus ConsentStatus { get; init; } = ConsentStatus.Pending;
    public DateTimeOffset? ExecutedUtc { get; init; }
    public PagedQueryResult? Result { get; init; }
    public string? ErrorMessage { get; init; }
}