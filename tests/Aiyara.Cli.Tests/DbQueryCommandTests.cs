using Aiyara.Cli.Commands.Db;
using Aiyara.Database;
using Aiyara.Database.Connections;
using Aiyara.Database.Execution;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Cli.Tests;

public sealed class DbQueryCommandTests
{
    private readonly InMemoryConnectionStore _store = new();
    private readonly AesGcmCredentialProtector _protector = new();
    private readonly SchemaCache _cache = new();

    private async Task SeedAsync(string name, DatabaseType type = DatabaseType.SQLite)
    {
        await _store.SaveAsync(new DatabaseConnection
        {
            Name = name,
            DatabaseType = type,
            EncryptedConnectionString = _protector.Protect($"Data Source={name}.db")
        });
        _cache.Set(name, new SchemaSnapshot
        {
            ConnectionName = name,
            CapturedUtc = DateTimeOffset.UtcNow,
            Entities = [new SchemaEntity { Name = "Items", EntityKind = SchemaEntityKind.Table, Fields = [] }]
        });
    }

    [Fact]
    public async Task Query_UnknownConnection_Fails()
    {
        QueryCommand cmd = new(_store, _cache, name: "ghost", question: "find all items", executeQuery: false, allowExecution: false, isInteractive: false);
        CommandResult result = await cmd.RunAsync();
        Assert.False(result.Success);
    }

    [Fact]
    public async Task Query_DisabledConnection_Fails()
    {
        await _store.SaveAsync(new DatabaseConnection
        {
            Name = "off",
            DatabaseType = DatabaseType.SQLite,
            EncryptedConnectionString = _protector.Protect("x"),
            IsEnabled = false
        });
        QueryCommand cmd = new(_store, _cache, name: "off", question: "find all items", executeQuery: false, allowExecution: false, isInteractive: false);
        CommandResult result = await cmd.RunAsync();
        Assert.False(result.Success);
    }

    [Fact]
    public async Task Query_GenerateOnly_ReturnsSuccessWithoutExecution()
    {
        await SeedAsync("mydb");
        QueryCommand cmd = new(_store, _cache, name: "mydb", question: "list all items", executeQuery: false, allowExecution: false, isInteractive: false);
        CommandResult result = await cmd.RunAsync();
        Assert.True(result.Success);
        // Data is the generated statement string (or generation skipped message)
        Assert.NotNull(result.Data);
    }

    [Fact]
    public async Task Query_NoExecuteFlag_DoesNotCallExecutor()
    {
        await SeedAsync("mydb");
        bool executorCalled = false;
        QueryCommand cmd = new(
            _store, _cache,
            name: "mydb",
            question: "select all",
            executeQuery: false,
            allowExecution: false,
            isInteractive: false,
            onExecute: _ => { executorCalled = true; return Task.FromResult(0); });
        await cmd.RunAsync();
        Assert.False(executorCalled);
    }

    [Fact]
    public async Task Query_NonInteractive_AutoDeniesExecution()
    {
        await SeedAsync("mydb");
        bool executorCalled = false;
        QueryCommand cmd = new(
            _store, _cache,
            name: "mydb",
            question: "select all",
            executeQuery: true,
            allowExecution: false,
            isInteractive: false,
            onExecute: _ => { executorCalled = true; return Task.FromResult(0); });
        CommandResult result = await cmd.RunAsync();
        Assert.False(executorCalled);
        Assert.Contains("denied", result.Message, StringComparison.OrdinalIgnoreCase);
    }
}