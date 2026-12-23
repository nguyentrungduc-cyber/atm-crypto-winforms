namespace AtmCrypto.WinForms;

// Giao diện dùng chung cho tab DES và AES. Phần xử lý được truyền vào qua hàm.
internal sealed class SymmetricView : UserControl
{
    // Font đơn cách giúp chuỗi khóa hex (16–64 ký tự) dễ đọc và đối chiếu hơn.
    private readonly Font keyFont = new("Consolas", 9.5f);

    private readonly TextBox keyBox = new() { Dock = DockStyle.Fill };
    private readonly TextBox inputBox = new() { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };
    private readonly TextBox outputBox = new() { Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, ReadOnly = true };
    private readonly Label message = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };

    internal SymmetricView(
        string name,
        string keyHint,
        Func<string> generateKey,
        Func<string, string, string> encrypt,
        Func<string, string, string> decrypt,
        string sampleKey,
        string sampleCiphertext)
    {
        keyBox.Font = keyFont;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        void AddRow(Control control, float percent = 0)
        {
            layout.RowStyles.Add(percent > 0
                ? new RowStyle(SizeType.Percent, percent)
                : new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(control, 0, layout.RowCount++);
        }

        layout.RowCount = 0;
        keyBox.AccessibleName = $"Khóa {name}";
        inputBox.AccessibleName = $"Văn bản đầu vào {name}";
        outputBox.AccessibleName = $"Kết quả {name}";

        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true };
        actions.Controls.AddRange([
            NewButton("Sinh khóa", () =>
            {
                keyBox.Text = generateKey();
                SetMessage($"Đã sinh khóa {name} mới.", isError: false);
            }),
            NewButton("Mã hóa", () => Run(encrypt, "Đã mã hóa.")),
            NewButton("Giải mã", () => Run(decrypt, "Đã giải mã.")),
            NewButton("Chuyển kết quả lên", () =>
            {
                if (outputBox.Text.Length == 0)
                {
                    SetMessage("Chưa có kết quả để chuyển lên.", isError: true);
                    return;
                }

                string text = outputBox.Text;
                inputBox.Text = text;
                SetMessage("Đã chuyển kết quả lên ô đầu vào.", isError: false);
            }),
            NewButton("Dùng ví dụ", () =>
            {
                keyBox.Text = sampleKey;
                inputBox.Text = sampleCiphertext;
                Run(decrypt, $"Đã nạp ví dụ OpenSSL ({name}) và giải mã thành công.");
            })
        ]);

        var hint = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = SystemColors.GrayText,
            Text = "Chế độ CBC, đệm PKCS7, khóa dạng hex, bản mã Base64(IV || dữ liệu mã hóa). IV sinh ngẫu nhiên mỗi lần mã hóa."
        };

        AddRow(new Label { Text = $"Khóa {name} (hex): {keyHint}", AutoSize = true });
        AddRow(keyBox);
        AddRow(new Label { Text = "Bản rõ (UTF-8) hoặc bản mã (Base64)", AutoSize = true });
        AddRow(inputBox, 50);
        AddRow(actions);
        AddRow(new Label { Text = "Kết quả", AutoSize = true });
        AddRow(outputBox, 50);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.Controls.Add(message, 0, layout.RowCount++);
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        layout.Controls.Add(hint, 0, layout.RowCount++);
        Controls.Add(layout);

        // Đổi khóa hoặc đầu vào thì xóa kết quả cũ.
        keyBox.TextChanged += (_, _) => ClearResult();
        inputBox.TextChanged += (_, _) => ClearResult();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            keyFont.Dispose();
        }

        base.Dispose(disposing);
    }

    private static Button NewButton(string text, Action onClick)
    {
        var button = new Button { Text = text, AutoSize = true };
        button.Click += (_, _) => onClick();
        return button;
    }

    private void Run(Func<string, string, string> cipher, string success)
    {
        ClearResult();
        try
        {
            outputBox.Text = cipher(inputBox.Text, keyBox.Text);
            SetMessage(success, isError: false);
        }
        catch (FormatException error)
        {
            SetMessage(error.Message, isError: true);
        }
    }

    private void ClearResult()
    {
        outputBox.Clear();
        message.Text = string.Empty;
        message.ForeColor = SystemColors.ControlText;
    }

    private void SetMessage(string text, bool isError)
    {
        message.Text = text;
        message.ForeColor = isError ? Color.DarkRed : SystemColors.ControlText;
    }
}
