using System.Security.Cryptography;

namespace AtmCrypto.WinForms.Algorithms;

// AES: khóa 16, 24 hoặc 32 byte (32, 48 hoặc 64 ký tự hex).
internal static class AesCipher
{
    // Mặc định sinh khóa AES-256.
    internal static string GenerateKey() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    internal static string Encrypt(string plaintext, string keyHex)
    {
        using Aes aes = Create(keyHex);
        return SymmetricFormat.Encrypt(aes, plaintext);
    }

    internal static string Decrypt(string ciphertextBase64, string keyHex)
    {
        using Aes aes = Create(keyHex);
        return SymmetricFormat.Decrypt(aes, ciphertextBase64);
    }

    private static Aes Create(string keyHex)
    {
        byte[] key = SymmetricFormat.ParseHexKey(keyHex);
        if (key.Length is not (16 or 24 or 32))
        {
            throw new FormatException("Khóa AES phải có 32, 48 hoặc 64 ký tự hex (128, 192 hoặc 256 bit).");
        }

        Aes aes = Aes.Create();
        try
        {
            aes.Key = key;
            return aes;
        }
        catch
        {
            aes.Dispose();
            throw;
        }
    }
}
