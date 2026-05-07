using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Schema;

public interface ISchemaInspector
{
    Task<SchemaSnapshot> InspectFullAsync(string connectionString, CancellationToken ct = default);
    Task<SchemaEntity> InspectEntityAsync(string connectionString, string entityName, CancellationToken ct = default);
}