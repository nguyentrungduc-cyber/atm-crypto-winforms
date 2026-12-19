// Cho phép dùng StringBuilder để ghép các cặp chữ thành chuỗi hiển thị.
using System.Text;
// Cho phép gọi PlayfairCipher từ thư mục Algorithms.
using AtmCrypto.WinForms.Algorithms;

// Không gian tên nhóm các lớp giao diện của ứng dụng WinForms.
namespace AtmCrypto.WinForms;

// Đây là một UserControl có thể đặt vào tab Playfair. internal giới hạn lớp trong dự án. sealed không cho lớp khác kế thừa.
internal sealed class PlayfairView : UserControl
{
    // Khóa cố định được điền khi bấm nút Dùng ví dụ.
    private const string SampleKey = "PLAYFAIR EXAMPLE";
    // Bản rõ cố định để chạy cùng khóa mẫu.
    private const string SamplePlaintext = "HIDE THE GOLD IN THE TREE STUMP";

    // Ô nhập khóa bám mép trên của ô bố cục. AccessibleName là tên mà trình đọc màn hình dùng.
    // readonly giữ tham chiếu đến cùng một TextBox, còn nội dung Text của nó vẫn thay đổi được.
    private readonly TextBox keyBox = new() { Dock = DockStyle.Top, AccessibleName = "Khóa Playfair" };

    // Ô để người dùng nhập bản rõ khi mã hóa hoặc bản mã khi giải mã.
    private readonly TextBox inputBox = new()
    {
        // Cho nhập nhiều dòng, có thanh cuộn dọc và lấp đầy ô bố cục.
        Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill,
        // Tên mô tả ô nhập cho công cụ trợ năng.
        AccessibleName = "Văn bản đầu vào"
    };

    // Ô hiển thị kết quả do chương trình tạo.
    private readonly TextBox outputBox = new()
    {
        // Kết quả có thể xuống dòng và cuộn dọc. ReadOnly cho phép đọc và sao chép nhưng không cho gõ sửa.
        Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = true, Dock = DockStyle.Fill,
        // Tên mô tả ô kết quả cho công cụ trợ năng.
        AccessibleName = "Kết quả Playfair"
    };

    // Ô hiển thị các cặp chữ mà thuật toán nhận vào, ví dụ HI DE TH.
    private readonly TextBox pairsBox = new()
    {
        // Ô chiếm toàn bộ vùng dành cho nó, có thể cuộn dọc và chỉ cho đọc.
        Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = true, Dock = DockStyle.Fill,
        // Tên mô tả ô hiển thị cặp chữ cho công cụ trợ năng.
        AccessibleName = "Các cặp đầu vào"
    };

    // Nhãn thông báo lấp đầy ô bố cục, căn giữa theo chiều dọc và sát trái theo chiều ngang.
    private readonly Label message = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    // Dành chỗ cho 25 nhãn của bảng 5×5. BuildDetails sẽ tạo nhãn thật cho từng phần tử.
    private readonly Label[] squareCells = new Label[PlayfairCipher.SquareSize * PlayfairCipher.SquareSize];

    // Constructor chạy khi MainForm tạo một PlayfairView để gắn vào tab Playfair.
    internal PlayfairView()
    {
        // Bảng bố cục ngoài cùng chia giao diện thành vùng thao tác và vùng minh họa.
        var layout = new TableLayoutPanel
        {
            // Lấp đầy tab, chừa lề 16 ở mỗi cạnh và bố trí hai cột trong một hàng.
            Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 2, RowCount = 1
        };
        // Cột trái dùng 68% chiều rộng dành cho các ô nhập, nút bấm và kết quả.
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        // Cột phải dùng 32% chiều rộng dành cho bảng khóa và các cặp chữ.
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        // Hàng duy nhất chiếm toàn bộ chiều cao còn lại bên trong lề.
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        // Controls.Add nhận thứ tự cột rồi hàng, cả hai đếm từ 0. Chèn phần thao tác vào bên trái.
        layout.Controls.Add(BuildForm(), 0, 0);
        // Chèn bảng khóa và danh sách cặp chữ vào cột phải.
        layout.Controls.Add(BuildDetails(), 1, 0);
        // Gắn bảng bố cục vào danh sách control con của PlayfairView để nó hiện trên tab.
        Controls.Add(layout);

        // += đăng ký hàm xử lý sự kiện. Hai dấu _ bỏ qua đối tượng phát sự kiện và thông tin sự kiện.
        // Khi khóa đổi, kết quả và bảng khóa cũ đều hết hiệu lực.
        keyBox.TextChanged += (_, _) => ClearResult(clearSquare: true);
        // Khi chỉ đổi đầu vào, xóa kết quả cũ nhưng giữ bảng khóa vì khóa vẫn như cũ.
        inputBox.TextChanged += (_, _) => ClearResult(clearSquare: false);
    }

    // Tạo vùng bên trái và trả về bảng bố cục để constructor gắn vào giao diện.
    private TableLayoutPanel BuildForm()
    {
        // Dùng một cột để xếp các thành phần theo thứ tự từ trên xuống trong tám hàng.
        var form = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 8 };
        // Cột duy nhất trải hết chiều rộng của vùng bên trái.
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        // Hàng 0 tự lấy chiều cao vừa với nhãn khóa.
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Khóa
        // Hàng 1 tự lấy chiều cao vừa với ô nhập khóa.
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        // Hàng 2 tự lấy chiều cao vừa với nhãn đầu vào.
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Đầu vào
        // Hàng 3 cấp cho ô nhập văn bản một nửa chiều cao còn lại sau các hàng cố định và tự co giãn.
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        // Hàng 4 tự điều chỉnh chiều cao theo nhóm nút thao tác.
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Nút thao tác
        // Hàng 5 tự điều chỉnh chiều cao theo nhãn Kết quả.
        form.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Kết quả
        // Hàng 6 cấp nửa chiều cao còn lại cho ô kết quả, bằng với ô nhập văn bản.
        form.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        // Hàng 7 dành chiều cao cố định 44 cho dòng thông báo hoặc lỗi.
        form.RowStyles.Add(new RowStyle(SizeType.Absolute, 44)); // Thông báo

        // Tạo nút mã hóa với chữ hiển thị vừa kích thước nút.
        var encryptButton = new Button { Text = "Mã hóa", AutoSize = true };
        // Tạo nút giải mã, cũng tự tính kích thước theo nội dung.
        var decryptButton = new Button { Text = "Giải mã", AutoSize = true };
        // Tạo nút điền và chạy ví dụ có sẵn.
        var sampleButton = new Button { Text = "Dùng ví dụ", AutoSize = true };
        // Bấm Mã hóa thì gọi RunCipher với decrypt là false.
        encryptButton.Click += (_, _) => RunCipher(decrypt: false);
        // Bấm Giải mã thì gọi cùng hàm với decrypt là true.
        decryptButton.Click += (_, _) => RunCipher(decrypt: true);
        // Dùng một khối lệnh vì nút ví dụ cần điền dữ liệu rồi mới chạy.
        sampleButton.Click += (_, _) =>
        {
            // Điền khóa mẫu vào ô khóa.
            keyBox.Text = SampleKey;
            // Điền bản rõ mẫu vào ô văn bản.
            inputBox.Text = SamplePlaintext;
            // Chạy mã hóa ngay để người dùng thấy kết quả mẫu.
            RunCipher(decrypt: false);
        };

        // FlowLayoutPanel xếp các nút cạnh nhau. WrapContents = false giữ chúng trên một hàng.
        // AutoSize lấy chiều cao theo các nút và DockStyle.Fill kéo nhóm nút rộng hết ô.
        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = false };
        // Thêm cả ba nút theo đúng thứ tự hiển thị từ trái sang phải.
        actions.Controls.AddRange([encryptButton, decryptButton, sampleButton]);

        // Đặt nhãn Khóa Playfair ở hàng 0 của cột duy nhất.
        form.Controls.Add(new Label { Text = "Khóa Playfair", AutoSize = true }, 0, 0);
        // Đặt ô nhập khóa ở hàng 1, ngay dưới nhãn.
        form.Controls.Add(keyBox, 0, 1);
        // Đặt nhãn hướng dẫn loại dữ liệu có thể nhập ở hàng 2.
        form.Controls.Add(new Label { Text = "Bản rõ hoặc bản mã", AutoSize = true }, 0, 2);
        // Đặt ô nhập văn bản ở hàng 3.
        form.Controls.Add(inputBox, 0, 3);
        // Đặt nhóm Mã hóa, Giải mã và Dùng ví dụ ở hàng 4.
        form.Controls.Add(actions, 0, 4);
        // Đặt nhãn Kết quả ở hàng 5.
        form.Controls.Add(new Label { Text = "Kết quả", AutoSize = true }, 0, 5);
        // Đặt ô chứa kết quả ở hàng 6.
        form.Controls.Add(outputBox, 0, 6);
        // Đặt nhãn báo trạng thái hoặc báo lỗi ở hàng cuối.
        form.Controls.Add(message, 0, 7);
        // Trả vùng thao tác cho bảng bố cục ngoài cùng.
        return form;
    }

    // Tạo vùng bên phải, gồm bảng khóa, cặp chữ đầu vào và dòng chú thích.
    private TableLayoutPanel BuildDetails()
    {
        // Dùng một cột và năm hàng, chừa lề trái 12 để tạo khoảng cách với vùng thao tác.
        var details = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Margin = new Padding(12, 0, 0, 0)
        };
        // Cột duy nhất dùng hết chiều rộng của vùng bên phải.
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        // Hàng 0 cao vừa với nhãn Bảng khóa 5×5.
        details.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        // Hàng 1 cao cố định 142 để đặt lưới bảng khóa.
        details.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
        // Hàng 2 cao vừa với nhãn Các cặp đầu vào.
        details.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        // Hàng 3 dùng toàn bộ chiều cao còn lại cho ô hiển thị các cặp chữ.
        details.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        // Hàng 4 cao cố định 76 để đặt lời giải thích về chuẩn hóa và chữ đệm.
        details.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));

        // Lấy kích thước 5 từ thuật toán để lưới giao diện có đúng số ô.
        const int size = PlayfairCipher.SquareSize;
        // Tạo lưới chứa mỗi chữ khóa trong một ô riêng.
        var square = new TableLayoutPanel
        {
            // Đặt tên trợ năng, cho lưới lấp đầy vùng chứa và tạo 5 cột.
            AccessibleName = "Bảng khóa Playfair 5×5", Dock = DockStyle.Fill, ColumnCount = size,
            // Tạo 5 hàng và vẽ đường viền đơn giữa các ô.
            RowCount = size, CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        };
        // Chạy 5 lượt để khai báo lần lượt 5 cột và 5 hàng.
        for (int index = 0; index < size; index++)
        {
            // Mỗi cột rộng 100% chia cho 5, tức 20%. 100f chỉ rõ đây là số thực float.
            square.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / size));
            // Mỗi hàng cũng chiếm 20% chiều cao của lưới.
            square.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / size));
        }

        // Duyệt mảng một chiều gồm 25 vị trí, từ chỉ số 0 đến 24.
        for (int index = 0; index < squareCells.Length; index++)
        {
            // Tạo nhãn rỗng lấp đầy một ô và căn chữ vào giữa ô theo cả hai chiều.
            squareCells[index] = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            // Phần dư index % 5 là cột, phép chia nguyên index / 5 là hàng. Ví dụ index 7 nằm ở cột 2, hàng 1.
            square.Controls.Add(squareCells[index], index % size, index / size);
        }

        // Tạo nhãn ghi chú về quy ước xử lý văn bản của Playfair.
        var hint = new Label
        {
            // Lấp đầy ô chứa rồi căn dòng chú thích sang trái và giữa theo chiều dọc.
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
            // Đây là lời chú thích người dùng thấy dưới danh sách cặp chữ.
            Text = "Bản rõ và khóa bỏ dấu, dùng I/J chung ô. Đệm X hoặc Q. Giải mã giữ nguyên ký tự đệm."
        };
        // Đặt nhãn Bảng khóa 5×5 lên trên lưới.
        details.Controls.Add(new Label { Text = "Bảng khóa 5×5", AutoSize = true }, 0, 0);
        // Đặt lưới 25 ô ở hàng 1.
        details.Controls.Add(square, 0, 1);
        // Đặt nhãn Các cặp đầu vào ở hàng 2.
        details.Controls.Add(new Label { Text = "Các cặp đầu vào", AutoSize = true }, 0, 2);
        // Đặt ô hiển thị cặp chữ ngay dưới nhãn ở hàng 3.
        details.Controls.Add(pairsBox, 0, 3);
        // Đặt dòng chú thích ở hàng cuối.
        details.Controls.Add(hint, 0, 4);
        // Trả về vùng minh họa để đặt ở bên phải của tab.
        return details;
    }

    // Nối các nút trên giao diện với thuật toán. decrypt là true để giải mã và false để mã hóa.
    private void RunCipher(bool decrypt)
    {
        // Xóa kết quả và bảng khóa của lần chạy trước để tránh hiển thị dữ liệu cũ nếu lần này lỗi.
        ClearResult(clearSquare: true);
        // Thử tạo bảng khóa, xử lý đầu vào và cập nhật giao diện.
        try
        {
            // Lấy nội dung ô khóa và tạo đối tượng PlayfairCipher chứa bảng khóa tương ứng.
            var cipher = new PlayfairCipher(keyBox.Text);
            // Duyệt đồng thời 25 vị trí trong lưới giao diện và trong chuỗi bảng khóa.
            for (int index = 0; index < squareCells.Length; index++)
            {
                // Đổi ký tự ở vị trí index thành chuỗi một chữ để gán cho thuộc tính Text của nhãn.
                squareCells[index].Text = cipher.Square[index].ToString();
            }

            // Toán tử ? : chọn Decrypt nếu decrypt là true, ngược lại chọn Encrypt.
            // Hai kết quả của tuple được tách vào pairs (cặp đầu vào) và output (văn bản đầu ra).
            var (pairs, output) = decrypt ? cipher.Decrypt(inputBox.Text) : cipher.Encrypt(inputBox.Text);
            // Chuẩn bị bộ đệm rỗng để thêm khoảng trắng giữa các cặp khi hiển thị.
            var display = new StringBuilder(pairs.Length);
            // Tăng index thêm 2 mỗi lượt vì một cặp gồm đúng hai chữ.
            for (int index = 0; index < pairs.Length; index += 2)
            {
                // Các cặp từ cặp thứ hai trở đi cần có khoảng trắng ngăn cách phía trước.
                if (index > 0)
                {
                    // Chèn một dấu cách vào chuỗi hiển thị.
                    display.Append(' ');
                }
                // Chép đúng hai ký tự của pairs từ vị trí index vào bộ đệm.
                display.Append(pairs, index, 2);
            }

            // Chuyển bộ đệm thành chuỗi, ví dụ từ HIDE thành HI DE, rồi đưa vào ô danh sách cặp.
            pairsBox.Text = display.ToString();
            // Đưa bản mã hoặc bản rõ đã chuẩn hóa vào ô Kết quả.
            outputBox.Text = output;
            // Dùng lại cờ decrypt để chọn đúng thông báo hoàn thành.
            message.Text = decrypt ? "Đã giải mã thành bản rõ đã chuẩn hóa." : "Đã mã hóa.";
        }
        // Thuật toán ném FormatException khi khóa hoặc văn bản sai quy ước nhập.
        catch (FormatException error)
        {
            // Hiện lý do ngay trên tab để người dùng sửa dữ liệu và thử lại.
            message.Text = error.Message;
        }
    }

    // Xóa phần hiển thị cũ. clearSquare quyết định có xóa cả chữ trong bảng khóa không.
    private void ClearResult(bool clearSquare)
    {
        // Làm trống ô kết quả.
        outputBox.Clear();
        // Làm trống ô liệt kê các cặp đầu vào.
        pairsBox.Clear();
        // Bỏ thông báo hoàn thành hoặc báo lỗi của lần trước.
        message.Text = string.Empty;
        // Chỉ đi qua các ô bảng khóa khi được yêu cầu xóa bảng.
        if (clearSquare)
        {
            // Duyệt 25 nhãn đã được tạo trong BuildDetails.
            foreach (Label cell in squareCells)
            {
                // Xóa chữ trong ô, giữ nguyên nhãn và vị trí của ô để lần sau điền lại.
                cell.Text = string.Empty;
            }
        }
    }
}
