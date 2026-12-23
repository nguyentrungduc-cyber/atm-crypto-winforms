using System.Security.Cryptography;
using System.Text;

namespace AtmCrypto.WinForms.Algorithms;

// Phần dùng chung của DES và AES: khóa dạng hex, bản rõ UTF-8, bản mã Base64(IV || dữ liệu mã hóa).
internal static class SymmetricFormat
{
    // Báo lỗi nếu byte sau giải mã không phải UTF-8 hợp lệ (thường do sai khóa).
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    internal static byte[] ParseHexKey(string keyHex)
    {
        if (string.IsNullOrWhiteSpace(keyHex))
        {
            throw new FormatException("Vui lòng nhập khóa hoặc bấm \"Sinh khóa\".");
        }

        // Cho phép dán khóa có khoảng trắng hoặc dấu gạch nối.
        string hex = string.Concat(keyHex.Where(c => !char.IsWhiteSpace(c) && c != '-'));
        if (hex.Length == 0)
        {
            throw new FormatException("Vui lòng nhập khóa hoặc bấm \"Sinh khóa\".");
        }

        if (hex.Length % 2 != 0 || !hex.All(char.IsAsciiHexDigit))
        {
            throw new FormatException("Khóa phải là chuỗi hex (0-9, A-F) có số ký tự chẵn.");
        }

        return Convert.FromHexString(hex);
    }

    // Mã hóa chế độ CBC, đệm PKCS7, IV ngẫu nhiên đặt ở đầu bản mã.
    internal static string Encrypt(SymmetricAlgorithm algorithm, string plaintext)
    {
        if (string.IsNullOrEmpty(plaintext))
        {
            throw new FormatException("Vui lòng nhập bản rõ cần mã hóa.");
        }

        algorithm.GenerateIV();
        byte[] iv = algorithm.IV;
        byte[] cipher = algorithm.EncryptCbc(StrictUtf8.GetBytes(plaintext), iv, PaddingMode.PKCS7);
        return Convert.ToBase64String([.. iv, .. cipher]);
    }

    internal static string Decrypt(SymmetricAlgorithm algorithm, string base64)
    {
        if (string.IsNullOrWhiteSpace(base64))
        {
            throw new FormatException("Vui lòng nhập bản mã Base64 cần giải mã.");
        }

        byte[] data;
        try
        {
            data = Convert.FromBase64String(base64.Trim());
        }
        catch (FormatException)
        {
            throw new FormatException("Bản mã không đúng định dạng Base64.");
        }

        int blockBytes = algorithm.BlockSize / 8;
        if (data.Length < 2 * blockBytes || data.Length % blockBytes != 0)
        {
            throw new FormatException("Độ dài bản mã không hợp lệ (thiếu IV hoặc bị cắt mất dữ liệu).");
        }

        try
        {
            byte[] plain = algorithm.DecryptCbc(data[blockBytes..], data[..blockBytes], PaddingMode.PKCS7);
            return StrictUtf8.GetString(plain);
        }
        catch (Exception error) when (error is CryptographicException or DecoderFallbackException)
        {
            throw new FormatException("Giải mã thất bại: sai khóa hoặc bản mã đã bị thay đổi.");
        }
    }
}
