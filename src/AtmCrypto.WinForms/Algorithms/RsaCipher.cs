using System.Security.Cryptography;
using System.Text;

namespace AtmCrypto.WinForms.Algorithms;


/*
 |<------------------------- 1 khối RSA-2048 = 256 byte (2048 bit) ------------------------->|
 | 0x00   | Seed ngẫu nhiên | lHash (SHA-256) | Đệm 0x00 (PS)    | 0x01   | Bản rõ M         |
 | 1 byte |     32 byte     |     32 byte     | 0 .. 190 byte    | 1 byte | tối đa 190 byte  | 
 */


// Để gom 4 thông tin của một cặp khóa RSA trả về từ hàm RsaCipher.GenerateKeyPair()
internal readonly record struct RsaKeyPair(
    string PublicKeyPem,
    string PrivateKeyPem,
    int KeySizeBits, // Độ dài khóa theo bit (mặc định 2048)
    int MaxPlaintextBytes);

internal static class RsaCipher
{
    // Kích thước khóa mặc định 2048 bit (256 byte)
    internal const int DefaultKeySizeBits = 2048;

    // Khóa tối thiểu 1024 bit để đủ chỗ cho phần đệm OAEP-SHA256.
    private const int MinKeySizeBits = 1024;

    // Phần đệm OAEP với SHA-256 (32 byte) chiếm 2 * 32 + 2 = 66 byte trong mỗi khối.
    // Với khóa 2048 bit (256 byte), dữ liệu tối đa là 256 - 66 = 190 byte UTF-8.
    private const int OaepSha256OverheadBytes = 2 * 32 + 2;

    private static readonly RSAEncryptionPadding EncryptionPadding = RSAEncryptionPadding.OaepSHA256;

    // Bật kiểm tra UTF-8 nghiêm ngặt để phát hiện ngay nếu byte giải mã không hợp lệ.
    private static readonly UTF8Encoding StrictUtf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    internal static int DefaultMaxPlaintextBytes => GetMaxPlaintextBytes(DefaultKeySizeBits);

    internal static int GetMaxPlaintextBytes(int keySizeBits) => (keySizeBits / 8) - OaepSha256OverheadBytes;

    // Tạo một cặp khóa RSA mới và xuất ở định dạng PEM chuẩn (SubjectPublicKeyInfo và PKCS#8).
    internal static RsaKeyPair GenerateKeyPair(int keySizeBits = DefaultKeySizeBits)
    {
        if (keySizeBits < MinKeySizeBits || keySizeBits % 8 != 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(keySizeBits),
                $"Kích thước khóa RSA phải là bội số của 8 và tối thiểu {MinKeySizeBits} bit.");
        }

        using RSA rsa = RSA.Create(keySizeBits);
        string publicKeyPem = rsa.ExportSubjectPublicKeyInfoPem();
        string privateKeyPem = rsa.ExportPkcs8PrivateKeyPem();

        return new RsaKeyPair(
            publicKeyPem,
            privateKeyPem,
            rsa.KeySize,
            GetMaxPlaintextBytes(rsa.KeySize));
    }

    // Mã hóa chuỗi UTF-8 ngắn bằng khóa công khai (PEM), trả về bản mã Base64.
    internal static string Encrypt(string plaintext, string publicKeyPem)
    {
        if (string.IsNullOrEmpty(plaintext))
        {
            throw new FormatException("Vui lòng nhập bản rõ cần mã hóa.");
        }

        using RSA rsa = ImportKey(publicKeyPem, expectPrivate: false);

        int maxBytes = GetMaxPlaintextBytes(rsa.KeySize);
        byte[] plainBytes = StrictUtf8.GetBytes(plaintext);
        if (plainBytes.Length > maxBytes)
        {
            throw new FormatException(
                $"Dữ liệu quá dài ({plainBytes.Length} byte UTF-8). " +
                $"RSA-{rsa.KeySize} (OAEP-SHA256) chỉ mã hóa tối đa {maxBytes} byte.");
        }

        byte[] cipherBytes = rsa.Encrypt(plainBytes, EncryptionPadding);
        return Convert.ToBase64String(cipherBytes);
    }

    // Giải mã bản mã Base64 bằng khóa riêng tương ứng (PEM), khôi phục chuỗi UTF-8 gốc.
    internal static string Decrypt(string ciphertextBase64, string privateKeyPem)
    {
        if (string.IsNullOrWhiteSpace(ciphertextBase64))
        {
            throw new FormatException("Vui lòng nhập bản mã Base64 cần giải mã.");
        }

        using RSA rsa = ImportKey(privateKeyPem, expectPrivate: true);

        byte[] cipherBytes;
        try
        {
            cipherBytes = Convert.FromBase64String(ciphertextBase64.Trim());
        }
        catch (FormatException)
        {
            throw new FormatException("Bản mã không đúng định dạng Base64.");
        }

        int expectedBytes = rsa.KeySize / 8;
        if (cipherBytes.Length != expectedBytes)
        {
            throw new FormatException(
                $"Độ dài bản mã ({cipherBytes.Length} byte) không khớp với khóa RSA-{rsa.KeySize} (cần {expectedBytes} byte).");
        }

        byte[] plainBytes;
        try
        {
            plainBytes = rsa.Decrypt(cipherBytes, EncryptionPadding);
        }
        catch (CryptographicException)
        {
            throw new FormatException(
                "Giải mã thất bại: khóa riêng không khớp với khóa công khai đã mã hóa, hoặc bản mã bị sai lệch.");
        }

        try
        {
            return StrictUtf8.GetString(plainBytes);
        }
        catch (DecoderFallbackException)
        {
            throw new FormatException("Dữ liệu sau giải mã không phải chuỗi UTF-8 hợp lệ.");
        }
    }

    // Thử đọc kích thước khóa và giới hạn byte từ khóa công khai PEM để hiển thị trên giao diện.
    internal static bool TryGetPublicKeyLimits(string publicKeyPem, out int keySizeBits, out int maxPlaintextBytes)
    {
        keySizeBits = 0;
        maxPlaintextBytes = 0;

        if (string.IsNullOrWhiteSpace(publicKeyPem))
        {
            return false;
        }

        try
        {
            using RSA rsa = ImportKey(publicKeyPem, expectPrivate: false);
            keySizeBits = rsa.KeySize;
            maxPlaintextBytes = GetMaxPlaintextBytes(rsa.KeySize);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    // Nạp khóa từ chuỗi PEM và kiểm tra đúng loại khóa (công khai khi mã hóa, riêng khi giải mã).
    private static RSA ImportKey(string keyPem, bool expectPrivate)
    {
        if (string.IsNullOrWhiteSpace(keyPem))
        {
            throw new FormatException(
                expectPrivate
                    ? "Vui lòng tạo cặp khóa hoặc nhập khóa riêng (PEM)."
                    : "Vui lòng tạo cặp khóa hoặc nhập khóa công khai (PEM).");
        }

        ReadOnlySpan<char> trimmed = keyPem.AsSpan().Trim();
        if (!PemEncoding.TryFind(trimmed, out PemFields fields))
        {
            throw new FormatException(
                expectPrivate
                    ? "Khóa riêng không đúng định dạng PEM (cần -----BEGIN PRIVATE KEY-----)."
                    : "Khóa công khai không đúng định dạng PEM (cần -----BEGIN PUBLIC KEY-----).");
        }

        // Không chấp nhận chuỗi dư thừa ngoài khối PEM (tránh dán nhầm hai khóa cùng lúc).
        if (fields.Location.Start.Value != 0 || fields.Location.End.Value != trimmed.Length)
        {
            throw new FormatException("Vui lòng chỉ nhập đúng một khối khóa PEM hợp lệ.");
        }

        ReadOnlySpan<char> label = trimmed[fields.Label];
        ValidatePemLabel(label, expectPrivate);

        RSA rsa = RSA.Create();
        try
        {
            rsa.ImportFromPem(trimmed);

            if (rsa.KeySize < MinKeySizeBits || GetMaxPlaintextBytes(rsa.KeySize) <= 0)
            {
                throw new FormatException(
                    $"Kích thước khóa RSA ({rsa.KeySize} bit) quá nhỏ, cần tối thiểu {MinKeySizeBits} bit.");
            }

            return rsa;
        }
        catch (FormatException)
        {
            rsa.Dispose();
            throw;
        }
        catch (Exception ex) when (ex is ArgumentException or CryptographicException)
        {
            rsa.Dispose();
            throw new FormatException(
                expectPrivate
                    ? "Khóa riêng không hợp lệ hoặc dữ liệu khóa bị hỏng."
                    : "Khóa công khai không hợp lệ hoặc dữ liệu khóa bị hỏng.");
        }
    }

    private static void ValidatePemLabel(ReadOnlySpan<char> label, bool expectPrivate)
    {
        bool isPublicLabel = label.SequenceEqual("PUBLIC KEY") || label.SequenceEqual("RSA PUBLIC KEY");
        bool isPrivateLabel = label.SequenceEqual("PRIVATE KEY") || label.SequenceEqual("RSA PRIVATE KEY");
        bool isEncryptedPrivateLabel = label.SequenceEqual("ENCRYPTED PRIVATE KEY");

        if (!expectPrivate)
        {
            if (isPrivateLabel || isEncryptedPrivateLabel)
            {
                throw new FormatException("Mã hóa phải dùng khóa công khai (PUBLIC KEY), không dùng khóa riêng.");
            }

            if (!isPublicLabel)
            {
                throw new FormatException("Khóa công khai không hợp lệ. Cần định dạng PEM (-----BEGIN PUBLIC KEY-----).");
            }

            return;
        }

        if (isPublicLabel)
        {
            throw new FormatException("Giải mã phải dùng khóa riêng (PRIVATE KEY), không thể dùng khóa công khai.");
        }

        if (isEncryptedPrivateLabel)
        {
            throw new FormatException("Chưa hỗ trợ khóa riêng có mật khẩu (ENCRYPTED PRIVATE KEY).");
        }

        if (!isPrivateLabel)
        {
            throw new FormatException("Khóa riêng không hợp lệ. Cần định dạng PEM (-----BEGIN PRIVATE KEY-----).");
        }
    }
}
