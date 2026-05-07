namespace Aiyara.Database.Connections;

public interface ICredentialProtector
{
    byte[] Protect(string plaintext);
    string Unprotect(byte[] ciphertext);
}