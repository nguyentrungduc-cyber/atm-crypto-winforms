using System.Text;
using AtmCrypto.WinForms.Algorithms;

namespace AtmCrypto.WinForms;

internal sealed class PlayfairView : UserControl
{
    private const string SampleKey = "PLAYFAIR EXAMPLE";
    private const string SamplePlaintext = "HIDE THE GOLD IN THE TREE STUMP";

    private readonly TextBox keyBox = new() { Dock = DockStyle.Top, AccessibleName = "Khóa Playfair" };
    private readonly TextBox inputBox = new()
    {
        Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill,
        AccessibleName = "Văn bản đầu vào"
    };
    private readonly TextBox outputBox = new()
    {
        Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = true, Dock = DockStyle.Fill,
        AccessibleName = "Kết quả Playfair"
    };
    private readonly TextBox pairsBox = new()
    {
        Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = true, Dock = DockStyle.Fill,
        AccessibleName = "Các cặp đầu vào"
    };
    private readonly Label message = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label[] squareCells = new Label[PlayfairCipher.SquareSize * PlayfairCipher.SquareSize];

    internal PlayfairView()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 2, RowCount = 1
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(BuildForm(), 0, 0);
        layout.Controls.Add(BuildDetails(), 1, 0);
        Controls.Add(layout);

        keyBox.TextChanged += (_, _) => ClearResult(clearSquare: true);
        inputBox.TextChanged += (_, _) => ClearResult(clearSquare: false);
    }

    private TableLayoutPanel BuildForm()
    {
        var form = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8 };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Khóa
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Đầu vào
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Nút thao tác
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Kết quả
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44)); // Thông báo

        var encryptButton = new Button { Text = "Mã hóa", AutoSize = true };
        var decryptButton = new Button { Text = "Giải mã", AutoSize = true };
        var sampleButton = new Button { Text = "Dùng ví dụ", AutoSize = true };
        encryptButton.Click += (_, _) => RunCipher(decrypt: false);
        decryptButton.Click += (_, _) => RunCipher(decrypt: true);
        sampleButton.Click += (_, _) =>
        {
            keyBox.Text = SampleKey;
            inputBox.Text = SamplePlaintext;
            RunCipher(decrypt: false);
        };

        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = false };
        actions.Controls.AddRange([encryptButton, decryptButton, sampleButton]);

        form.Controls.Add(new Label { Text = "Khóa Playfair", AutoSize = true }, 0, 0);
        form.Controls.Add(keyBox, 0, 1);
        form.Controls.Add(new Label { Text = "Bản rõ hoặc bản mã", AutoSize = true }, 0, 2);
        form.Controls.Add(inputBox, 0, 3);
        form.Controls.Add(actions, 0, 4);
        form.Controls.Add(new Label { Text = "Kết quả", AutoSize = true }, 0, 5);
        form.Controls.Add(outputBox, 0, 6);
        form.Controls.Add(message, 0, 7);
        return form;
    }

    private TableLayoutPanel BuildDetails()
    {
        var details = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Margin = new Padding(12, 0, 0, 0)
        };
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        details.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        details.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
        details.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        details.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        details.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));

        const int size = PlayfairCipher.SquareSize;
        var square = new TableLayoutPanel
        {
            AccessibleName = "Bảng khóa Playfair 5×5", Dock = DockStyle.Fill, ColumnCount = size,
            RowCount = size, CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        };
        for (int index = 0; index < size; index++)
        {
            square.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / size));
            square.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / size));
        }

        for (int index = 0; index < squareCells.Length; index++)
        {
            squareCells[index] = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            square.Controls.Add(squareCells[index], index % size, index / size);
        }

        var hint = new Label
        {
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
            Text = "Bản rõ và khóa bỏ dấu, dùng I/J chung ô. Đệm X hoặc Q. Giải mã giữ nguyên ký tự đệm."
        };
        details.Controls.Add(new Label { Text = "Bảng khóa 5×5", AutoSize = true }, 0, 0);
        details.Controls.Add(square, 0, 1);
        details.Controls.Add(new Label { Text = "Các cặp đầu vào", AutoSize = true }, 0, 2);
        details.Controls.Add(pairsBox, 0, 3);
        details.Controls.Add(hint, 0, 4);
        return details;
    }

    private void RunCipher(bool decrypt)
    {
        ClearResult(clearSquare: true);
        try
        {
            var cipher = new PlayfairCipher(keyBox.Text);
            for (int index = 0; index < squareCells.Length; index++)
            {
                squareCells[index].Text = cipher.Square[index].ToString();
            }

            var (pairs, output) = decrypt ? cipher.Decrypt(inputBox.Text) : cipher.Encrypt(inputBox.Text);
            var display = new StringBuilder(pairs.Length);
            for (int index = 0; index < pairs.Length; index += 2)
            {
                if (index > 0)
                {
                    display.Append(' ');
                }
                display.Append(pairs, index, 2);
            }

            pairsBox.Text = display.ToString();
            outputBox.Text = output;
            message.Text = decrypt ? "Đã giải mã thành bản rõ đã chuẩn hóa." : "Đã mã hóa.";
        }
        catch (FormatException error)
        {
            message.Text = error.Message;
        }
    }

    private void ClearResult(bool clearSquare)
    {
        outputBox.Clear();
        pairsBox.Clear();
        message.Text = string.Empty;
        if (clearSquare)
        {
            foreach (Label cell in squareCells)
            {
                cell.Text = string.Empty;
            }
        }
    }
}
