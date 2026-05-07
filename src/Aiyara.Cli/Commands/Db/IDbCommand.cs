namespace Aiyara.Cli.Commands.Db;

public interface IDbCommand
{
    Task<int> ExecuteAsync(CancellationToken ct = default);
}