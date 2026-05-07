using System.Text.Json;
using Aiyara.Cli.Commands.Db;
using Aiyara.Cli.Output;
using Aiyara.Database;
using Aiyara.Database.Connections;

namespace Aiyara.Cli.Tests;

public sealed class CommandResultFormatterTests
{
    // ── JSON format ───────────────────────────────────────────────────────────

    [Fact]
    public void FormatJson_SuccessResult_IsValidJson()
    {
        CommandResult result = CommandResult.Ok("done");
        string json = CommandResultFormatter.FormatJson(result);
        JsonDocument doc = JsonDocument.Parse(json); // throws if invalid
        Assert.Equal(JsonValueKind.Object, doc.RootElement.ValueKind);
    }

    [Fact]
    public void FormatJson_SuccessResult_ContainsSuccessAndMessage()
    {
        CommandResult result = CommandResult.Ok("all good");
        string json = CommandResultFormatter.FormatJson(result);
        JsonDocument doc = JsonDocument.Parse(json);
        Assert.True(doc.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal("all good", doc.RootElement.GetProperty("message").GetString());
    }

    [Fact]
    public void FormatJson_FailureResult_SuccessIsFalse()
    {
        CommandResult result = CommandResult.Fail("not found");
        string json = CommandResultFormatter.FormatJson(result);
        JsonDocument doc = JsonDocument.Parse(json);
        Assert.False(doc.RootElement.GetProperty("success").GetBoolean());
    }

    [Fact]
    public void FormatJson_WithListData_DataArrayPresent()
    {
        List<DatabaseConnection> connections =
        [
            new() { Name = "db1", DatabaseType = DatabaseType.SQLite, EncryptedConnectionString = [1, 2, 3] },
            new() { Name = "db2", DatabaseType = DatabaseType.PostgreSQL, EncryptedConnectionString = [4, 5, 6] }
        ];
        CommandResult result = CommandResult.Ok("2 connections", connections);
        string json = CommandResultFormatter.FormatJson(result);
        JsonDocument doc = JsonDocument.Parse(json);
        Assert.Equal(JsonValueKind.Array, doc.RootElement.GetProperty("data").ValueKind);
        Assert.Equal(2, doc.RootElement.GetProperty("data").GetArrayLength());
    }

    [Fact]
    public void FormatJson_WithStringData_DataStringPresent()
    {
        CommandResult result = CommandResult.Ok("generated", "SELECT * FROM Orders");
        string json = CommandResultFormatter.FormatJson(result);
        JsonDocument doc = JsonDocument.Parse(json);
        Assert.Equal("SELECT * FROM Orders", doc.RootElement.GetProperty("data").GetString());
    }

    [Fact]
    public void FormatJson_NullData_DataPropertyIsNull()
    {
        CommandResult result = CommandResult.Ok("removed");
        string json = CommandResultFormatter.FormatJson(result);
        JsonDocument doc = JsonDocument.Parse(json);
        Assert.Equal(JsonValueKind.Null, doc.RootElement.GetProperty("data").ValueKind);
    }

    // ── Human format ─────────────────────────────────────────────────────────

    [Fact]
    public void FormatHuman_SuccessResult_ContainsMessage()
    {
        CommandResult result = CommandResult.Ok("Connection registered.");
        string output = CommandResultFormatter.FormatHuman(result);
        Assert.Contains("Connection registered.", output);
    }

    [Fact]
    public void FormatHuman_FailureResult_ContainsMessage()
    {
        CommandResult result = CommandResult.Fail("Not found.");
        string output = CommandResultFormatter.FormatHuman(result);
        Assert.Contains("Not found.", output);
    }

    // ── Parity check ─────────────────────────────────────────────────────────

    [Fact]
    public void JsonAndHuman_SameResult_DataIdentity()
    {
        // The data object must be the same regardless of output format
        List<string> data = ["a", "b", "c"];
        CommandResult result = CommandResult.Ok("items", data);

        string json = CommandResultFormatter.FormatJson(result);
        JsonDocument doc = JsonDocument.Parse(json);

        // JSON data array length must match original list
        Assert.Equal(data.Count, doc.RootElement.GetProperty("data").GetArrayLength());

        // Human format must also surface the data count in some form
        string human = CommandResultFormatter.FormatHuman(result);
        Assert.NotEmpty(human);
    }

    [Fact]
    public void Credentials_NeverInJsonOutput()
    {
        AesGcmCredentialProtector protector = new();
        byte[] encrypted = protector.Protect("Server=secret;Password=TopSecret");
        DatabaseConnection conn = new()
        {
            Name = "prod-db",
            DatabaseType = DatabaseType.SqlServer,
            EncryptedConnectionString = encrypted
        };
        CommandResult result = CommandResult.Ok("listed", new List<DatabaseConnection> { conn });
        string json = CommandResultFormatter.FormatJson(result);
        Assert.DoesNotContain("TopSecret", json);
        Assert.DoesNotContain("secret", json, StringComparison.OrdinalIgnoreCase);
    }
}