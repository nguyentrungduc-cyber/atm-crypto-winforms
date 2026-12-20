using System.Text;
using AtmCrypto.WinForms.Algorithms;

namespace AtmCrypto.WinForms;

internal sealed class RsaView : UserControl
{
    private const string SamplePlaintext = "An toàn mạng";

    // Font đơn cách giúp chuỗi khóa PEM dễ đọc hơn trong hai ô khóa.
    private readonly Font keyFont = new("Consolas", 8.5f);

    private readonly TextBox inputBox = new()
    {
        Multiline = true,
        ScrollBars = ScrollBars.Vertical,
        Dock = DockStyle.Fill,
        AccessibleName = "Văn bản đầu vào RSA"
    };

    private readonly TextBox outputBox = new()
    {
        Multiline = true,
        ScrollBars = ScrollBars.Vertical,
        ReadOnly = true,
        Dock = DockStyle.Fill,
        AccessibleName = "Kết quả RSA"
    };

    private readonly TextBox publicKeyBox = new()
    {
        Multiline = true,
        ScrollBars = ScrollBars.Vertical,
        Dock = DockStyle.Fill,
        AccessibleName = "Khóa công khai RSA"
    };

    private readonly TextBox privateKeyBox = new()
    {
        Multiline = true,
        ScrollBars = ScrollBars.Vertical,
        Dock = DockStyle.Fill,
        AccessibleName = "Khóa riêng RSA"
    };

    private readonly Label byteCountLabel = new()
    {
        AutoSize = true,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleRight,
        ForeColor = SystemColors.GrayText
    };

    private readonly Label keyStatusLabel = new()
    {
        AutoSize = true,
        Margin = new Padding(8, 6, 0, 0),
        ForeColor = SystemColors.GrayText
    };

    private readonly Label message = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private int currentMaxPlaintextBytes = RsaCipher.DefaultMaxPlaintextBytes;

    /*
     * Cột 0, hàng 0: BuildForm() tạo vùng bên trái (54%), gồm ô nhập văn bản, nút thao tác, kết quả và thông báo.
     * Cột 1, hàng 0: BuildKeysPanel() tạo vùng bên phải (46%), gồm nút tạo khóa, ô khóa công khai và ô khóa riêng PEM.
     */
    internal RsaView()
    {
        publicKeyBox.Font = keyFont;
        privateKeyBox.Font = keyFont;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 2,
            RowCount = 1
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(BuildForm(), 0, 0);
        layout.Controls.Add(BuildKeysPanel(), 1, 0);
        Controls.Add(layout);

        // Xóa kết quả cũ khi người dùng đổi đầu vào hoặc đổi khóa để không giữ kết quả lỗi thời.
        inputBox.TextChanged += (_, _) =>
        {
            ClearResult();
            UpdateByteCount();
        };

        publicKeyBox.TextChanged += (_, _) =>
        {
            ClearResult();
            UpdateKeyStatus();
            UpdateByteCount();
        };

        privateKeyBox.TextChanged += (_, _) => ClearResult();

        UpdateKeyStatus();
        UpdateByteCount();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            keyFont.Dispose();
        }

        base.Dispose(disposing);
    }

    // Tạo vùng thao tác bên trái: đầu vào, nút mã hóa/giải mã, kết quả và thông báo lỗi.
    private TableLayoutPanel BuildForm()
    {
        var form = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6 };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // Nhãn đầu vào + đếm byte
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 50));  // Ô đầu vào
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // Nhóm nút thao tác
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // Nhãn kết quả
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 50));  // Ô kết quả
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 52)); // Thông báo / lỗi

        var inputHeader = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0)
        };
        inputHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        inputHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        inputHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        inputHeader.Controls.Add(new Label { Text = "Bản rõ (UTF-8) hoặc bản mã (Base64)", AutoSize = true }, 0, 0);
        inputHeader.Controls.Add(byteCountLabel, 1, 0);

        var encryptButton = new Button { Text = "Mã hóa", AutoSize = true };
        var decryptButton = new Button { Text = "Giải mã", AutoSize = true };
        var moveOutputButton = new Button { Text = "Chuyển kết quả lên", AutoSize = true };
        var sampleButton = new Button { Text = "Dùng ví dụ", AutoSize = true };

        encryptButton.Click += (_, _) => RunCipher(decrypt: false);
        decryptButton.Click += (_, _) => RunCipher(decrypt: true);
        moveOutputButton.Click += (_, _) => MoveOutputToInput();
        sampleButton.Click += (_, _) => RunSample();

        var actions = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            WrapContents = true
        };
        actions.Controls.AddRange([encryptButton, decryptButton, moveOutputButton, sampleButton]);

        form.Controls.Add(inputHeader, 0, 0);
        form.Controls.Add(inputBox, 0, 1);
        form.Controls.Add(actions, 0, 2);
        form.Controls.Add(new Label { Text = "Kết quả", AutoSize = true }, 0, 3);
        form.Controls.Add(outputBox, 0, 4);
        form.Controls.Add(message, 0, 5);
        return form;
    }

    // Tạo vùng bên phải: nút tạo cặp khóa và hai ô PEM cho khóa công khai / khóa riêng.
    private TableLayoutPanel BuildKeysPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Margin = new Padding(12, 0, 0, 0)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // Nút tạo cặp khóa + trạng thái khóa
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // Nhãn khóa công khai
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));  // Ô khóa công khai
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));     // Nhãn khóa riêng
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));  // Ô khóa riêng
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 62)); // Ghi chú quy ước

        var generateKeyButton = new Button { Text = "Tạo cặp khóa 2048-bit", AutoSize = true };
        generateKeyButton.Click += (_, _) => GenerateKeys();

        var keyBar = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            WrapContents = true,
            Margin = new Padding(0, 0, 0, 4)
        };
        keyBar.Controls.AddRange([generateKeyButton, keyStatusLabel]);

        var hint = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Text = "Mã hóa dùng khóa công khai (Public Key), giải mã dùng khóa riêng tương ứng (Private Key). " +
                   "Định dạng PEM, đệm OAEP-SHA256, bản mã Base64."
        };

        panel.Controls.Add(keyBar, 0, 0);
        panel.Controls.Add(new Label { Text = "Khóa công khai (PEM — dùng để mã hóa)", AutoSize = true }, 0, 1);
        panel.Controls.Add(publicKeyBox, 0, 2);
        panel.Controls.Add(new Label { Text = "Khóa riêng (PEM — dùng để giải mã)", AutoSize = true }, 0, 3);
        panel.Controls.Add(privateKeyBox, 0, 4);
        panel.Controls.Add(hint, 0, 5);
        return panel;
    }

    // Sinh cặp khóa RSA-2048 mới, giữ nguyên ô đầu vào để thuận tiện thử giải mã bằng khóa khác.
    private void GenerateKeys()
    {
        RsaKeyPair pair = RsaCipher.GenerateKeyPair();
        // Đổi ký tự xuống dòng sang chuẩn Windows (\r\n) để TextBox hiển thị đúng nhiều dòng.
        publicKeyBox.Text = pair.PublicKeyPem.ReplaceLineEndings();
        privateKeyBox.Text = pair.PrivateKeyPem.ReplaceLineEndings();
        SetMessage(
            $"Đã tạo cặp khóa RSA-{pair.KeySizeBits} mới (tối đa {pair.MaxPlaintextBytes} byte UTF-8).",
            isError: false);
    }

    // Tạo cặp khóa demo mới, điền chuỗi mẫu "An toàn mạng" và chạy mã hóa ngay.
    private void RunSample()
    {
        GenerateKeys();
        inputBox.Text = SamplePlaintext;
        RunCipher(decrypt: false);
        if (outputBox.Text.Length > 0)
        {
            SetMessage(
                $"Đã tạo khóa mẫu và mã hóa \"{SamplePlaintext}\". Bấm \"Chuyển kết quả lên\" rồi \"Giải mã\" để kiểm tra.",
                isError: false);
        }
    }

    // Chuyển nội dung ô Kết quả lên ô Đầu vào để thử giải mã nhanh mà không phải sao chép thủ công.
    private void MoveOutputToInput()
    {
        if (outputBox.Text.Length == 0)
        {
            SetMessage("Chưa có kết quả để chuyển lên ô đầu vào.", isError: true);
            return;
        }

        string text = outputBox.Text;
        inputBox.Text = text;
        SetMessage("Đã chuyển kết quả lên ô đầu vào.", isError: false);
    }

    // Thực thi mã hóa hoặc giải mã. Luôn xóa kết quả cũ trước khi chạy để không hiện nhầm khi có lỗi.
    private void RunCipher(bool decrypt)
    {
        ClearResult();
        try
        {
            if (decrypt)
            {
                outputBox.Text = RsaCipher.Decrypt(inputBox.Text, privateKeyBox.Text);
                SetMessage("Đã giải mã bằng khóa riêng và khôi phục chuỗi UTF-8.", isError: false);
            }
            else
            {
                outputBox.Text = RsaCipher.Encrypt(inputBox.Text, publicKeyBox.Text);
                int byteCount = Encoding.UTF8.GetByteCount(inputBox.Text);
                SetMessage(
                    $"Đã mã hóa {byteCount} byte UTF-8 bằng khóa công khai thành bản mã Base64.",
                    isError: false);
            }
        }
        catch (FormatException error)
        {
            SetMessage(error.Message, isError: true);
        }
    }

    private void UpdateKeyStatus()
    {
        if (string.IsNullOrWhiteSpace(publicKeyBox.Text))
        {
            currentMaxPlaintextBytes = RsaCipher.DefaultMaxPlaintextBytes;
            keyStatusLabel.Text = $"Chưa có khóa · Tối đa {currentMaxPlaintextBytes} byte";
            return;
        }

        if (RsaCipher.TryGetPublicKeyLimits(publicKeyBox.Text, out int keyBits, out int maxBytes))
        {
            currentMaxPlaintextBytes = maxBytes;
            keyStatusLabel.Text = $"RSA-{keyBits} · Tối đa {maxBytes} byte";
        }
        else
        {
            currentMaxPlaintextBytes = RsaCipher.DefaultMaxPlaintextBytes;
            keyStatusLabel.Text = "Khóa công khai chưa hợp lệ";
        }
    }

    private void UpdateByteCount()
    {
        int byteCount = Encoding.UTF8.GetByteCount(inputBox.Text);
        byteCountLabel.Text = $"{byteCount} byte UTF-8 (mã hóa tối đa {currentMaxPlaintextBytes} byte)";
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
