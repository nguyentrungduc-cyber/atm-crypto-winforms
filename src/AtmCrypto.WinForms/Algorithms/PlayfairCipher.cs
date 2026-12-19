using System.Text;

namespace AtmCrypto.WinForms.Algorithms;

internal sealed class PlayfairCipher
{
    internal const int SquareSize = 5;
    private const string Alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ";

    internal PlayfairCipher(string key)
    {
        string normalizedKey = Normalize(key);
        if (normalizedKey.Length == 0)
        {
            throw new FormatException("Nhập khóa có ít nhất một chữ cái A–Z.");
        }

        Square = new string((normalizedKey + Alphabet).Distinct().ToArray());
    }

    internal string Square { get; }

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
            // Không tạo cặp XX khi bản rõ có chữ X lặp hoặc chữ X đứng cuối.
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
            if (char.IsWhiteSpace(character))
            {
                continue;
            }

            char letter = char.ToUpperInvariant(character);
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

    private string Transform(string pairs, int shift)
    {
        var result = new StringBuilder(pairs.Length);
        for (int index = 0; index < pairs.Length; index += 2)
        {
            int first = Square.IndexOf(pairs[index]);
            int second = Square.IndexOf(pairs[index + 1]);
            int firstRow = first / SquareSize;
            int firstColumn = first % SquareSize;
            int secondRow = second / SquareSize;
            int secondColumn = second % SquareSize;

            if (firstRow == secondRow)
            {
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
