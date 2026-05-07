namespace Aiyara.Database.Schema.Models;

public sealed record SchemaSnapshot
{
    public required string ConnectionName { get; init; }
    public required DateTimeOffset CapturedUtc { get; init; }
    public bool IsPartial { get; init; }
    public IReadOnlyList<SchemaEntity> Entities { get; init; } = [];
}