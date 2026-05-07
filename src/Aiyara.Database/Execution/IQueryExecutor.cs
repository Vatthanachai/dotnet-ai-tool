using Aiyara.Database.Execution.Models;

namespace Aiyara.Database.Execution;

public interface IQueryExecutor
{
    Task<PagedQueryResult> ExecuteReadAsync(string connectionString, string statement, int pageSize = 20, CancellationToken ct = default);
    Task<int> ExecuteWriteAsync(string connectionString, string statement, CancellationToken ct = default);
}