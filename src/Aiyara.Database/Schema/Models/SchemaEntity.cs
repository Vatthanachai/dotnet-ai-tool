namespace Aiyara.Database.Schema.Models;

public sealed record SchemaEntity
{
    public required string Name { get; init; }
    public required SchemaEntityKind EntityKind { get; init; }
    public IReadOnlyList<SchemaField> Fields { get; init; } = [];
    public IReadOnlyList<SchemaRelationship> Relationships { get; init; } = [];
    public IReadOnlyList<SchemaIndex> Indexes { get; init; } = [];
}