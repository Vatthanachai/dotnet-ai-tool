using System.Security.Cryptography;
using System.Text;

namespace Aiyara.Database.Connections;

public sealed class AesGcmCredentialProtector : ICredentialProtector
{
    private const int KeySizeBytes = 32;
    private const int NonceSizeBytes = 12; // AES-GCM standard nonce
    private const int TagSizeBytes = 16;   // AES-GCM standard tag
    private static readonly byte[] s_applicationSalt = "Aiyara.Database.v1"u8.ToArray();

    private readonly byte[] _key;

    public AesGcmCredentialProtector()
    {
        _key = DeriveKey();
    }

    public byte[] Protect(string plaintext)
    {
        byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
        byte[] nonce = RandomNumberGenerator.GetBytes(NonceSizeBytes);
        byte[] ciphertext = new byte[plaintextBytes.Length];
        byte[] tag = new byte[TagSizeBytes];

        using AesGcm aes = new(_key, TagSizeBytes);
        aes.Encrypt(nonce, plaintextBytes, ciphertext, tag);

        // Layout: [nonce (12)] + [tag (16)] + [ciphertext (n)]
        byte[] result = new byte[NonceSizeBytes + TagSizeBytes + ciphertext.Length];
        nonce.CopyTo(result, 0);
        tag.CopyTo(result, NonceSizeBytes);
        ciphertext.CopyTo(result, NonceSizeBytes + TagSizeBytes);
        return result;
    }

    public string Unprotect(byte[] ciphertext)
    {
        if (ciphertext.Length < NonceSizeBytes + TagSizeBytes)
        {
            throw new CryptographicException("Ciphertext is too short to be valid.");
        }

        byte[] nonce = ciphertext[..NonceSizeBytes];
        byte[] tag = ciphertext[NonceSizeBytes..(NonceSizeBytes + TagSizeBytes)];
        byte[] encrypted = ciphertext[(NonceSizeBytes + TagSizeBytes)..];
        byte[] plaintext = new byte[encrypted.Length];

        using AesGcm aes = new(_key, TagSizeBytes);
        aes.Decrypt(nonce, encrypted, tag, plaintext);
        return Encoding.UTF8.GetString(plaintext);
    }

    private static byte[] DeriveKey()
    {
        byte[] machineId = GetMachineId();
        return HKDF.DeriveKey(HashAlgorithmName.SHA256, machineId, KeySizeBytes, s_applicationSalt);
    }

    private static byte[] GetMachineId()
    {
        // Cross-platform: derive from machine-id + username
        string machineIdSource = TryReadMachineId() + "|" + Environment.UserName;
        return Encoding.UTF8.GetBytes(machineIdSource);
    }

    private static string TryReadMachineId()
    {
        string[] candidates = ["/etc/machine-id", "/var/lib/dbus/machine-id"];
        foreach (string path in candidates)
        {
            if (File.Exists(path))
            {
                return File.ReadAllText(path).Trim();
            }
        }
        return Environment.MachineName;
    }
}