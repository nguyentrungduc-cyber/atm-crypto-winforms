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
