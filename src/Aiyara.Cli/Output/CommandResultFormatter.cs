using System.Text.Json;
using System.Text.Json.Serialization;
using Aiyara.Cli.Commands.Db;
using Aiyara.Database.Connections;

namespace Aiyara.Cli.Output;

public static class CommandResultFormatter
{
    private static readonly JsonSerializerOptions s_jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase), new DatabaseConnectionJsonConverter() }
    };

    public static string FormatJson(CommandResult result)
    {
        JsonOutput output = new(result.Success, result.Message, result.Data);
        return JsonSerializer.Serialize(output, s_jsonOptions);
    }

    public static string FormatHuman(CommandResult result)
    {
        string prefix = result.Success ? "✓" : "✗";
        return $"{prefix} {result.Message}";
    }

    public static void WriteToConsole(CommandResult result, bool useJson)
    {
        TextWriter target = result.Success ? Console.Out : Console.Error;
        target.WriteLine(useJson ? FormatJson(result) : FormatHuman(result));
    }

    private sealed record JsonOutput(bool Success, string Message, object? Data);
}

/// <summary>
/// Serialises DatabaseConnection without exposing EncryptedConnectionString bytes.
/// </summary>
internal sealed class DatabaseConnectionJsonConverter : JsonConverter<DatabaseConnection>
{
    public override DatabaseConnection Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => throw new NotSupportedException("Deserialisation of DatabaseConnection is not supported.");

    public override void Write(Utf8JsonWriter writer, DatabaseConnection value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("name", value.Name);
        writer.WriteString("type", value.DatabaseType.ToString());
        writer.WriteBoolean("enabled", value.IsEnabled);
        if (value.LastVerifiedUtc.HasValue)
        {
            writer.WriteString("lastVerifiedUtc", value.LastVerifiedUtc.Value.ToString("O"));
        }
        else
        {
            writer.WriteNull("lastVerifiedUtc");
        }
        writer.WriteEndObject();
    }
}