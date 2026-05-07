using Aiyara.Database.Connections;

namespace Aiyara.Database.Tests.unit;

public sealed class CredentialProtectorTests
{
    [Fact]
    public void Protect_ReturnsNonEmptyBytes()
    {
        AesGcmCredentialProtector sut = new();
        byte[] result = sut.Protect("Server=localhost;Database=Test;");
        Assert.NotEmpty(result);
    }

    [Fact]
    public void Protect_ProducesNonPlaintextOutput()
    {
        AesGcmCredentialProtector sut = new();
        string plaintext = "Server=localhost;Database=Test;";
        byte[] result = sut.Protect(plaintext);
        Assert.NotEqual(System.Text.Encoding.UTF8.GetBytes(plaintext), result);
    }

    [Fact]
    public void Unprotect_RoundtripsPlaintext()
    {
        AesGcmCredentialProtector sut = new();
        string original = "Server=localhost;Database=TestDb;User Id=sa;Password=Secret!";
        byte[] ciphertext = sut.Protect(original);
        string recovered = sut.Unprotect(ciphertext);
        Assert.Equal(original, recovered);
    }

    [Fact]
    public void Protect_ProducesDifferentOutputEachCall()
    {
        AesGcmCredentialProtector sut = new();
        string plaintext = "same-connection-string";
        byte[] first = sut.Protect(plaintext);
        byte[] second = sut.Protect(plaintext);
        // AES-GCM uses random nonce — ciphertexts must differ
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Unprotect_ThrowsOnTamperedCiphertext()
    {
        AesGcmCredentialProtector sut = new();
        byte[] ciphertext = sut.Protect("original");
        ciphertext[^1] ^= 0xFF; // flip last byte
        Assert.ThrowsAny<System.Security.Cryptography.CryptographicException>(() => sut.Unprotect(ciphertext));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Server=.;")]
    [InlineData("mongodb://user:pass@host:27017/db")]
    public void Unprotect_RoundtripsVariousConnectionStrings(string connectionString)
    {
        AesGcmCredentialProtector sut = new();
        Assert.Equal(connectionString, sut.Unprotect(sut.Protect(connectionString)));
    }
}