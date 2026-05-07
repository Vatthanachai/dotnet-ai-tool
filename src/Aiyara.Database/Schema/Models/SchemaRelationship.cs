namespace Aiyara.Database.Schema.Models;

public sealed record SchemaRelationship
{
    public required string Name { get; init; }
    public required RelationshipKind RelationshipKind { get; init; }
    public required string FromEntity { get; init; }
    public required string ToEntity { get; init; }
    public IReadOnlyList<string> FromFields { get; init; } = [];
    public IReadOnlyList<string> ToFields { get; init; } = [];
}