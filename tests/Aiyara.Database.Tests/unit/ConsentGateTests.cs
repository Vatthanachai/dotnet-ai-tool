using Aiyara.Database.Execution;

namespace Aiyara.Database.Tests.unit;

public sealed class ConsentGateTests
{
    [Fact]
    public async Task RequestRead_WithYesResponse_ReturnsApproved()
    {
        ConsentGate gate = new(new StringReader("y\n"), TextWriter.Null, isInteractive: true);
        ConsentStatus status = await gate.RequestAsync(QueryOperationType.Read, "SELECT 1", "test-db");
        Assert.Equal(ConsentStatus.Approved, status);
    }

    [Fact]
    public async Task RequestRead_WithNoResponse_ReturnsDenied()
    {
        ConsentGate gate = new(new StringReader("n\n"), TextWriter.Null, isInteractive: true);
        ConsentStatus status = await gate.RequestAsync(QueryOperationType.Read, "SELECT 1", "test-db");
        Assert.Equal(ConsentStatus.Denied, status);
    }

    [Fact]
    public async Task RequestRead_WithEmptyResponse_ReturnsDenied()
    {
        ConsentGate gate = new(new StringReader("\n"), TextWriter.Null, isInteractive: true);
        ConsentStatus status = await gate.RequestAsync(QueryOperationType.Read, "SELECT 1", "test-db");
        Assert.Equal(ConsentStatus.Denied, status);
    }

    [Fact]
    public async Task RequestWrite_WithExecutePhrase_ReturnsApproved()
    {
        ConsentGate gate = new(new StringReader("execute\n"), TextWriter.Null, isInteractive: true);
        ConsentStatus status = await gate.RequestAsync(QueryOperationType.Write, "DELETE FROM t WHERE id=1", "test-db");
        Assert.Equal(ConsentStatus.Approved, status);
    }

    [Fact]
    public async Task RequestWrite_WithoutExecutePhrase_ReturnsDenied()
    {
        ConsentGate gate = new(new StringReader("y\n"), TextWriter.Null, isInteractive: true);
        ConsentStatus status = await gate.RequestAsync(QueryOperationType.Write, "DELETE FROM t WHERE id=1", "test-db");
        Assert.Equal(ConsentStatus.Denied, status);
    }

    [Fact]
    public async Task NonInteractive_AutoDeniesAllRequests()
    {
        ConsentGate gate = new(TextReader.Null, TextWriter.Null, isInteractive: false);
        ConsentStatus read = await gate.RequestAsync(QueryOperationType.Read, "SELECT 1", "test-db");
        ConsentStatus write = await gate.RequestAsync(QueryOperationType.Write, "DELETE FROM t", "test-db");
        Assert.Equal(ConsentStatus.Denied, read);
        Assert.Equal(ConsentStatus.Denied, write);
    }

    [Fact]
    public async Task RequestRead_DisplaysStatementText()
    {
        StringWriter output = new();
        ConsentGate gate = new(new StringReader("n\n"), output, isInteractive: true);
        await gate.RequestAsync(QueryOperationType.Read, "SELECT * FROM Orders", "prod-db");
        string displayed = output.ToString();
        Assert.Contains("SELECT * FROM Orders", displayed);
        Assert.Contains("prod-db", displayed);
    }

    [Fact]
    public async Task RequestWrite_DisplaysWarningText()
    {
        StringWriter output = new();
        ConsentGate gate = new(new StringReader("\n"), output, isInteractive: true);
        await gate.RequestAsync(QueryOperationType.Write, "TRUNCATE Orders", "prod-db");
        string displayed = output.ToString();
        Assert.Contains("WRITE OPERATION", displayed);
    }
}