using Aiyara.Database.Execution;
using Aiyara.Database.Execution.Models;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Database.Drivers;

public sealed class SqlServerDriver : ISchemaInspector, IQueryExecutor
{
    public Task<SchemaSnapshot> InspectFullAsync(string connectionString, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<SchemaEntity> InspectEntityAsync(string connectionString, string entityName, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<PagedQueryResult> ExecuteReadAsync(string connectionString, string statement, int pageSize = 20, CancellationToken ct = default)
        => throw new NotImplementedException();

    public Task<int> ExecuteWriteAsync(string connectionString, string statement, CancellationToken ct = default)
        => throw new NotImplementedException();
}