# ATM Crypto

Ứng dụng WinForms cho phần A của đồ án An toàn mạng máy tính. Dự án có bốn tab Playfair, RSA, DES và AES: Playfair hiển thị bảng khóa 5×5 và các cặp đầu vào; RSA tạo cặp khóa 2048-bit (PEM) và mã hóa/giải mã OAEP-SHA256; DES và AES hỗ trợ sinh/nhập khóa hex, mã hóa và giải mã CBC-PKCS7 với bản mã `Base64(IV || Ciphertext)`.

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
- [x] RSA: tạo cặp khóa, mã hóa với khóa công khai và giải mã với khóa riêng trên giao diện.
- [x] DES và AES: nhập hoặc sinh khóa, mã hóa và giải mã văn bản.
- [x] Nối phần xử lý DES và AES với các nút trên giao diện.
- [x] Kiểm tra ví dụ có kết quả biết trước (Playfair, RSA, DES và AES với vector OpenSSL) và thêm nút **Dùng ví dụ** trên cả bốn tab.

Xác nhận với giảng viên phạm vi được phép sử dụng thư viện cho RSA, DES và AES trước khi chốt cách triển khai các thuật toán này.

## Thử Playfair

1. Mở tab **Playfair**, bấm **Dùng ví dụ**. Bản mã phải là `BMODZBXDNABEKUDMUIXMMOUVIF`.
2. Sao chép bản mã trước khi thay nội dung ô **Bản rõ hoặc bản mã**. Dán vào ô đó, giữ nguyên khóa và bấm **Giải mã**.
3. Kết quả phải là `HIDETHEGOLDINTHETREXESTUMP`. App giữ ký tự đệm để tránh xóa nhầm chữ gốc.

## Thử RSA

1. Mở tab **RSA**, bấm **Dùng ví dụ**. App tự tạo cặp khóa RSA-2048 mẫu (định dạng PEM), điền chuỗi `An toàn mạng` và mã hóa thành bản mã Base64.
2. Bấm **Chuyển kết quả lên** (hoặc sao chép bản mã vào ô đầu vào), giữ nguyên khóa riêng rồi bấm **Giải mã**. Kết quả phải khôi phục đúng chuỗi UTF-8 `An toàn mạng`.
3. Để kiểm tra lỗi khóa không khớp (RS02): giữ nguyên bản mã ở ô đầu vào, bấm **Tạo cặp khóa 2048-bit** để đổi sang cặp khóa khác rồi bấm **Giải mã**. App phải báo lỗi và xóa sạch ô **Kết quả**.
4. Để kiểm tra giới hạn độ dài: nhập chuỗi vượt quá `190` byte UTF-8 và bấm **Mã hóa**. App phải báo lỗi dữ liệu quá dài.

## Thử DES và AES

Chế độ CBC, đệm PKCS7, khóa dạng hex. Bản mã là Base64 của IV ghép với dữ liệu mã hóa. IV sinh ngẫu nhiên nên mỗi lần mã hóa cho kết quả khác nhau.

Bấm **Dùng ví dụ** trên tab **DES** hoặc **AES** (hoặc dán khóa và bản mã tạo bằng OpenSSL dưới đây rồi bấm **Giải mã**), kết quả phải là `An toàn mạng`. Sau đó có thể bấm **Chuyển kết quả lên** và bấm **Mã hóa** để kiểm tra sinh IV ngẫu nhiên.

| Tab | Khóa | Bản mã |
| --- | --- | --- |
| DES | `133457799BBCDFF1` | `AAECAwQFBgeyI2rmu435v+Nm3UU7vCnJ` |
| AES | `000102030405060708090A0B0C0D0E0F` | `AAECAwQFBgcICQoLDA0OD3IHdk7pm7QNta4vtAmm208=` |
