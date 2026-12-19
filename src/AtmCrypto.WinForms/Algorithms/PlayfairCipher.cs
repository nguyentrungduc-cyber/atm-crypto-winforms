using System.Text;

namespace AtmCrypto.WinForms.Algorithms;

internal sealed class PlayfairCipher
{
    // Ví dụ, chữ ở chỉ số 7 có hàng 7 / 5 = 1 và cột 7 % 5 = 2
    // tức hàng thứ 2, cột thứ 3 vì chỉ số bắt đầu từ 0
    internal const int SquareSize = 5; // bảng có 5 hàng × 5 cột

    // Chứa 25 chữ cái vừa đủ cho 25 ô
    // Không có J vì app quy đổi J thành I
    private const string Alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ";

    // constructor
    internal PlayfairCipher(string key)
    {
        // chuẩn hóa khóa: viết hoa, bỏ dấu tiếng Việt, đổi Đ thành D
        // đổi J thành I và bỏ các ký tự ngoài bảng chữ cái
        string normalizedKey = Normalize(key);

        // Nếu sau khi chuẩn hóa không còn chữ nào
        if (normalizedKey.Length == 0)
        {
            throw new FormatException("Nhập khóa có ít nhất một chữ cái A–Z.");
        }

        // Các chữ còn thiếu được lấy từ Alphabet
        // Distinct() bỏ chữ trùng
        // ToArray() chuyển các chữ thành mảng char[], rồi new string(...) ghép chúng thành chuỗi 25 ký tự lưu trong Square
        Square = new string((normalizedKey + Alphabet).Distinct().ToArray());
    }

    /*  Với khóa "BANANA", đọc Square theo từng nhóm 5 ký tự sẽ ra bảng
     *  B A N C D
     *  E F G H I
     *  K L M O P
     *  Q R S T U
     *  V W X Y Z
     */

    internal string Square { get; }

    // Phương thức Encrypt nhận một chuỗi plaintext và trả về hai chuỗi cùng lúc
    /*
     * Pairs là bản rõ đã chuẩn hóa, tách cặp và thêm ký tự đệm nếu cần
     * Output là bản mã sau khi mã hóa.
     */
    internal (string Pairs, string Output) Encrypt(string plaintext)
    {
        string letters = Normalize(plaintext);
        if (letters.Length == 0)
        {
            throw new FormatException("Bản rõ cần có ít nhất một chữ cái A–Z.");
        }

        var pairs = new StringBuilder(letters.Length);
        for (int index = 0; index < letters.Length;)
        {
            char first = letters[index++];
            pairs.Append(first);
            // Không tạo cặp XX khi bản rõ có chữ X lặp hoặc chữ X đứng cuối
            if (index == letters.Length || first == letters[index])
            {
                pairs.Append(first == 'X' ? 'Q' : 'X'); 
            }
            else
            {
                pairs.Append(letters[index++]);
            }
        }

        string input = pairs.ToString();
        return (input, Transform(input, shift: 1));
    }

    internal (string Pairs, string Output) Decrypt(string ciphertext)
    {
        var pairs = new StringBuilder(ciphertext.Length);
        
        foreach (char character in ciphertext)
        {
            // kiểm tra dấu cách, tab hoặc xuống dòng.
            // Nếu gặp, continue bỏ qua ký tự đó và chuyển sang ký tự tiếp theo.
            if (char.IsWhiteSpace(character))
            {
                continue;
            }
            // Đổi chữ thường thành chữ hoa.
            char letter = char.ToUpperInvariant(character);
            // báo lỗi nếu ký tự gốc nằm ngoài A–Z và a–z
            if (!char.IsAsciiLetter(character) || !Alphabet.Contains(letter))
            {
                throw new FormatException("Bản mã chỉ nhận A–Z trừ J. Có thể ngăn cặp bằng khoảng trắng.");
            }

            pairs.Append(letter);
        }

        if (pairs.Length == 0 || pairs.Length % 2 != 0)
        {
            throw new FormatException("Bản mã cần có số chữ cái chẵn và không được để trống.");
        }

        for (int index = 0; index < pairs.Length; index += 2)
        {
            if (pairs[index] == pairs[index + 1])
            {
                throw new FormatException("Hai chữ trong một cặp bản mã phải khác nhau.");
            }
        }

        string input = pairs.ToString();
        return (input, Transform(input, shift: -1));
    }

    private static string Normalize(string text)
    {
        var letters = new StringBuilder(text.Length);
        foreach (char character in text.Normalize(NormalizationForm.FormD))
        {
            char letter = char.ToUpperInvariant(character);
            letter = letter switch { 'J' => 'I', 'Đ' => 'D', _ => letter };
            if (Alphabet.Contains(letter))
            {
                letters.Append(letter);
            }
        }

        return letters.ToString();
    }

    // Đổi từng cặp chữ theo bảng khóa Playfair 5×5
    // shift = 1 để mã hóa, shift = -1 để giải mã
    private string Transform(string pairs, int shift)
    {

        var result = new StringBuilder(pairs.Length);

        for (int index = 0; index < pairs.Length; index += 2)
        {
            // vị trí của hai chữ trong chuỗi Square
            int first = Square.IndexOf(pairs[index]);
            int second = Square.IndexOf(pairs[index + 1]);
            // tính hàng và cột của hai chữ
            int firstRow = first / SquareSize;
            int firstColumn = first % SquareSize;
            int secondRow = second / SquareSize;
            int secondColumn = second % SquareSize;

            // hai chữ nằm cùng hàn
            if (firstRow == secondRow)
            {
                // // Dịch sang phải một ô
                firstColumn = Move(firstColumn, shift);
                secondColumn = Move(secondColumn, shift);
            }
            
            else if (firstColumn == secondColumn)
            {
                
                firstRow = Move(firstRow, shift);
                secondRow = Move(secondRow, shift);
            }
            else
            {
                (firstColumn, secondColumn) = (secondColumn, firstColumn);
            }

            result.Append(Square[firstRow * SquareSize + firstColumn]);
            result.Append(Square[secondRow * SquareSize + secondColumn]);
        }

        return result.ToString();
    }

    private static int Move(int position, int shift) => (position + shift + SquareSize) % SquareSize;
}
