namespace Aiyara.Cli.Commands.Db;

public sealed record CommandResult(bool Success, string Message, object? Data = null)
{
    public static CommandResult Ok(string message, object? data = null) => new(true, message, data);
    public static CommandResult Fail(string message) => new(false, message);
}