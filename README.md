# ATM Crypto

Ứng dụng WinForms cho phần A của đồ án An toàn mạng máy tính. Dự án có bốn tab Playfair, RSA, DES và AES. Tab Playfair đã có chức năng mã hóa, giải mã và hiển thị bảng khóa 5×5.

## Chạy trên Visual Studio

1. Bật workload **.NET desktop development** trong Visual Studio Installer và cài SDK .NET 9.
2. Mở `AtmCrypto.sln`.
3. Nhấn `F5` để chạy hoặc mở `MainForm.cs` trong Designer để chỉnh giao diện.

Có thể build và chạy trên Windows bằng terminal:

```powershell
dotnet build AtmCrypto.sln
dotnet run --project src/AtmCrypto.WinForms
```

## Cấu trúc

- `AtmCrypto.sln` chứa dự án WinForms cho Visual Studio.
- `src/AtmCrypto.WinForms/` chứa form chính và điểm khởi động ứng dụng.
- `src/AtmCrypto.WinForms/Algorithms/` chứa các tệp cho từng thuật toán. Viết phần xử lý dữ liệu tại đây và gọi từ sự kiện của form.
- `docs/bao-cao.md` là dàn ý để nhóm tổng hợp kết quả vào báo cáo `.doc`.
- `.gitignore` loại thư mục build và cấu hình Visual Studio cá nhân khỏi Git.

## Việc cần làm

- [x] Playfair: bảng khóa, xử lý cặp ký tự, mã hóa và giải mã trên giao diện.
- [ ] RSA: tạo cặp khóa, mã hóa với khóa công khai và giải mã với khóa riêng.
- [ ] DES và AES: nhập hoặc sinh khóa, mã hóa và giải mã văn bản.
- [ ] Nối phần xử lý RSA, DES và AES với các nút trên giao diện.
- [ ] Kiểm tra ví dụ có kết quả biết trước khi phù hợp và ghi lại kết quả demo.

Xác nhận với giảng viên phạm vi được phép sử dụng thư viện cho RSA, DES và AES trước khi chốt cách triển khai các thuật toán này.

## Thử Playfair

1. Mở tab **Playfair**, bấm **Dùng ví dụ**. Bản mã phải là `BMODZBXDNABEKUDMUIXMMOUVIF`.
2. Sao chép bản mã trước khi thay nội dung ô **Bản rõ hoặc bản mã**. Dán vào ô đó, giữ nguyên khóa và bấm **Giải mã**.
3. Kết quả phải là `HIDETHEGOLDINTHETREXESTUMP`. App giữ ký tự đệm để tránh xóa nhầm chữ gốc.
