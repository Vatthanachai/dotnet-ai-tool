namespace Aiyara.Database.Execution;

public sealed class ConsentGate(TextReader input, TextWriter output, bool isInteractive)
{
    private const string WriteConfirmPhrase = "execute";
    private const string Separator = "─────────────────────────────────────────────";

    public async Task<ConsentStatus> RequestAsync(
        QueryOperationType operationType,
        string statementText,
        string connectionName,
        CancellationToken ct = default)
    {
        if (!isInteractive)
        {
            return ConsentStatus.Denied;
        }

        await output.WriteLineAsync(Separator);

        if (operationType == QueryOperationType.Write)
        {
            await output.WriteLineAsync(" ⚠  WRITE OPERATION — DATA WILL BE MODIFIED");
        }
        else
        {
            await output.WriteLineAsync(" QUERY EXECUTION REQUEST");
        }

        await output.WriteLineAsync($" Connection : {connectionName}");
        await output.WriteLineAsync($" Operation  : {operationType.ToString().ToUpperInvariant()}");
        await output.WriteLineAsync(" Statement  :");
        await output.WriteLineAsync($"   {statementText}");
        await output.WriteLineAsync(Separator);

        if (operationType == QueryOperationType.Write)
        {
            await output.WriteAsync($" Type \"{WriteConfirmPhrase}\" to confirm, or press Enter to cancel: ");
            string? response = await ReadLineAsync(ct);
            return string.Equals(response?.Trim(), WriteConfirmPhrase, StringComparison.Ordinal)
                ? ConsentStatus.Approved
                : ConsentStatus.Denied;
        }

        await output.WriteAsync(" Allow execution? [y/N]: ");
        string? answer = await ReadLineAsync(ct);
        return string.Equals(answer?.Trim(), "y", StringComparison.OrdinalIgnoreCase)
            ? ConsentStatus.Approved
            : ConsentStatus.Denied;
    }

    private Task<string?> ReadLineAsync(CancellationToken ct) =>
        Task.Run(input.ReadLine, ct);
}