namespace Aiyara.Database.Schema.Models;

public sealed record SchemaIndex
{
    public required string Name { get; init; }
    public IReadOnlyList<string> IndexedFields { get; init; } = [];
    public bool IsUnique { get; init; }
}