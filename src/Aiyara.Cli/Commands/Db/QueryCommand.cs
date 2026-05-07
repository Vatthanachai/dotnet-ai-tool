using Aiyara.Database.Connections;
using Aiyara.Database.Execution;
using Aiyara.Database.Schema;
using Aiyara.Database.Schema.Models;

namespace Aiyara.Cli.Commands.Db;

public sealed class QueryCommand(
    IConnectionStore store,
    SchemaCache cache,
    string name,
    string question,
    bool executeQuery,
    bool allowExecution,
    bool isInteractive,
    Func<string, Task<int>>? onExecute = null)
{
    public async Task<CommandResult> RunAsync(CancellationToken ct = default)
    {
        DatabaseConnection? conn = await store.FindAsync(name);
        if (conn is null)
        {
            return CommandResult.Fail($"No connection named \"{name}\" found.");
        }
        if (!conn.IsEnabled)
        {
            return CommandResult.Fail($"Connection \"{name}\" is disabled.");
        }

        SchemaSnapshot? snapshot = cache.Get(name);
        string schemaContext = snapshot is not null
            ? $"Schema available: {snapshot.Entities.Count} entities."
            : "No cached schema — responses will use general knowledge only.";

        // Statement generation: in a full implementation this calls the Ollama prompt layer.
        // For now return a placeholder that includes the question and schema context.
        string generatedStatement = $"-- Generated for: {question}\n-- {schemaContext}\n-- [Ollama generation pending]";

        if (!executeQuery)
        {
            return CommandResult.Ok("Query generated (execution not requested).", generatedStatement);
        }

        if (!isInteractive && !allowExecution)
        {
            return CommandResult.Fail("Execution denied: non-interactive environment. Use --yes to allow read-only execution.");
        }

        if (onExecute is not null)
        {
            int affected = await onExecute(generatedStatement);
            return CommandResult.Ok($"Query executed. Rows affected: {affected}.", affected);
        }

        return CommandResult.Ok("Query generated. Provide an executor to run it.", generatedStatement);
    }
}