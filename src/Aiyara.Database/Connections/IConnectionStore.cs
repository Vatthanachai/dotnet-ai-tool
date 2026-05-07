namespace Aiyara.Database.Connections;

public interface IConnectionStore
{
    Task SaveAsync(DatabaseConnection connection);
    Task<DatabaseConnection?> FindAsync(string name);
    Task<IReadOnlyList<DatabaseConnection>> ListAsync();
    Task RemoveAsync(string name);
}