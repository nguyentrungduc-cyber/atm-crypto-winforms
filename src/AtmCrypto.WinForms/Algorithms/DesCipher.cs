using System.Security.Cryptography;

namespace AtmCrypto.WinForms.Algorithms;

// DES: khóa 8 byte (16 ký tự hex). Chỉ dùng để minh họa, không còn an toàn trong thực tế.
internal static class DesCipher
{
    internal static string GenerateKey()
    {
        using DES des = DES.Create();
        des.GenerateKey();
        return Convert.ToHexString(des.Key);
    }

    internal static string Encrypt(string plaintext, string keyHex)
    {
        using DES des = Create(keyHex);
        return SymmetricFormat.Encrypt(des, plaintext);
    }

    internal static string Decrypt(string ciphertextBase64, string keyHex)
    {
        using DES des = Create(keyHex);
        return SymmetricFormat.Decrypt(des, ciphertextBase64);
    }

    private static DES Create(string keyHex)
    {
        byte[] key = SymmetricFormat.ParseHexKey(keyHex);
        if (key.Length != 8)
        {
            throw new FormatException("Khóa DES phải đúng 16 ký tự hex (8 byte).");
        }

        if (DES.IsWeakKey(key) || DES.IsSemiWeakKey(key))
        {
            throw new FormatException("Đây là khóa DES yếu, vui lòng chọn khóa khác.");
        }

        DES des = DES.Create();
        try
        {
            des.Key = key;
            return des;
        }
        catch
        {
            des.Dispose();
            throw;
        }
    }
}
