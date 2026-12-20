# Dàn ý báo cáo phần A

1. **Thông tin nhóm** — họ tên, MSSV và phần việc của từng thành viên.
2. **Phạm vi** — mục tiêu, công nghệ và cách chạy ứng dụng.
3. **Thiết kế** — cấu trúc mã nguồn và cách giao diện gọi phần xử lý.
4. **Triển khai** — với mỗi thuật toán, trình bày nguyên lý, định dạng dữ liệu và khóa, các bước xử lý, ví dụ và ảnh demo.
5. **Kiểm thử** — ghi đầu vào, kết quả mong đợi và kết quả thực tế. Dùng khóa tạo riêng cho demo.
6. **Kết luận và tài liệu tham khảo** — nêu phần nhóm đã hoàn thành, giới hạn và nguồn tham khảo.

Tổng hợp nội dung đã thực hiện vào file `.doc` theo đề.

## Nội dung Playfair để đưa vào báo cáo

Playfair xử lý từng cặp chữ cái bằng một bảng khóa 5×5. Ứng dụng viết phần xử lý bằng C# trong `PlayfairCipher.cs` và hiển thị bảng khóa, các cặp đầu vào và kết quả trên tab Playfair.

Khóa và bản rõ được viết hoa, bỏ dấu tiếng Việt, chuyển Đ thành D và gộp J vào I. Ứng dụng giữ các chữ cái trong bảng và bỏ các ký tự còn lại. Để tạo bảng, app điền các chữ trong khóa theo thứ tự xuất hiện, bỏ chữ trùng, rồi điền các chữ còn thiếu theo thứ tự bảng chữ cái. Khi tách cặp, app dùng X nếu chữ đứng cuối hoặc hai chữ liên tiếp giống nhau. Nếu chữ cần đệm là X, app dùng Q thay vì tạo cặp XX.

- Cùng hàng: mã hóa dịch sang phải, giải mã dịch sang trái. Vị trí ở mép quay vòng sang phía đối diện.
- Cùng cột: mã hóa dịch xuống, giải mã dịch lên, cũng quay vòng ở mép.
- Khác hàng, khác cột: mỗi chữ giữ hàng của mình và nhận cột của chữ còn lại.

Với khóa `PLAYFAIR EXAMPLE` và bản rõ `HIDE THE GOLD IN THE TREE STUMP`, các cặp là `HI DE TH EG OL DI NT HE TR EX ES TU MP`. Bản mã mong đợi là `BMODZBXDNABEKUDMUIXMMOUVIF`. Giải mã trả về `HIDETHEGOLDINTHETREXESTUMP`. Chữ X giữa hai chữ E là đệm. Kết quả giữ đệm vì không thể biết chắc một chữ X hoặc Q có thuộc bản gốc hay không.

Khi demo, chụp một ảnh sau khi bấm **Dùng ví dụ** để thấy bảng khóa, cặp chữ và bản mã. Thử thêm bản mã lẻ `ABC` để chụp thông báo lỗi.

## Nội dung RSA để đưa vào báo cáo

RSA là thuật toán mã hóa bất đối xứng sử dụng một cặp khóa gồm khóa công khai (*Public Key*) để mã hóa và khóa riêng (*Private Key*) tương ứng để giải mã. Vì chi phí tính toán lớn và kích thước khối bị giới hạn theo độ dài khóa, RSA thường chỉ dùng để mã hóa văn bản ngắn hoặc trao đổi khóa phiên.

Phần xử lý RSA được cài đặt trong `RsaCipher.cs` dựa trên `System.Security.Cryptography.RSA` của .NET 9, nối với giao diện trong `RsaView.cs`:

- **Sinh khóa và định dạng khóa**: sinh cặp khóa mặc định 2048-bit (`RSA.Create(2048)`), xuất định dạng văn bản PEM chuẩn — khóa công khai dạng `SubjectPublicKeyInfo` (`-----BEGIN PUBLIC KEY-----`) và khóa riêng dạng `PKCS#8` (`-----BEGIN PRIVATE KEY-----`).
- **Định dạng dữ liệu và phần đệm**: bản rõ mã hóa sang mảng byte theo chuẩn UTF-8 (giữ nguyên dấu tiếng Việt); dùng lược đồ đệm `OAEP-SHA256` để ngẫu nhiên hóa bản mã và phát hiện giải mã sai khóa/bản mã bị sửa; bản mã đầu ra mã hóa sang chuỗi Base64 để hiển thị và sao chép trên WinForms.
- **Giới hạn độ dài bản rõ**: với khóa 2048-bit (256 byte) và phần đệm OAEP-SHA256 chiếm `2 × 32 + 2 = 66` byte, mỗi khối chỉ mã hóa tối đa `190` byte UTF-8. Khi nhập khóa có kích thước khác (tối thiểu 1024-bit), ứng dụng tự tính lại giới hạn tương ứng.
- **Xử lý lỗi**: kiểm tra đầu vào trống, định dạng PEM và đúng vai trò khóa (không cho dùng khóa riêng để mã hóa hoặc khóa công khai để giải mã), kiểm tra giới hạn byte UTF-8, kiểm tra định dạng Base64 và độ dài khối 256 byte, đồng thời bắt `CryptographicException` khi giải mã bằng khóa riêng khác hoặc bản mã bị sai lệch. Trước mỗi lần chạy hoặc khi thay đổi khóa/đầu vào, ô kết quả cũ đều được xóa để tránh hiểu nhầm là thao tác thành công.

Khi demo (ca RS01, RS02): bấm **Dùng ví dụ** để sinh cặp khóa demo mới và mã hóa chuỗi `An toàn mạng`, sau đó bấm **Chuyển kết quả lên** và **Giải mã** để chụp ảnh khôi phục đúng chuỗi tiếng Việt UTF-8. Tiếp theo bấm **Tạo cặp khóa 2048-bit** và bấm **Giải mã** lại để chụp ảnh báo lỗi sai khóa riêng, đồng thời thử chuỗi dài hơn 190 byte để chụp ảnh báo lỗi vượt giới hạn.

## Thiết kế giao diện Playfair và RSA

Form chính (`MainForm`) dùng `TabControl` gồm 4 tab tương ứng với 4 thuật toán. Giao diện từng thuật toán được tách thành các `UserControl` độc lập (`PlayfairView`, `RsaView`) và gắn vào tab trong hàm khởi tạo `MainForm.cs`. Cách tách này giúp hai thành viên làm việc song song mà không xung đột tệp `MainForm.Designer.cs`, đồng thời tách biệt hoàn toàn trạng thái khóa, đầu vào và kết quả giữa các tab.
