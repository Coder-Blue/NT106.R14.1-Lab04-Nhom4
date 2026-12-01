# Lab 04 - NT106.R14.1 - Nhóm 4

Đây là repo bài thực hành Lab 04 môn NT106 (làm việc với web server trong C#). Nhóm mình làm bằng WinForms, mỗi bài để riêng một project cho dễ sửa. Chạy project `NT106.R14.1-Lab04-Nhom4` là ra menu, bấm vô từng bài để mở form.

## Mấy bài trong repo

- **Bài 01 - Hiển thị HTML:** nhập URL rồi bấm GET, chương trình tải HTML bằng `WebRequest`/`WebResponse` và in ra `RichTextBox`. Có đọc charset từ header hoặc thẻ meta nên trang tiếng Việt không bị lỗi font.
- **Bài 02 - Download trang web:** nhập URL và chỗ lưu, tải trang về file `.html` rồi hiện nội dung lên form.
- **Bài 03 - Web Browser:** dùng WebView2 để lướt web, có nút back/forward/reload/home. Ngoài ra còn tải được HTML, tải hình ảnh, tải CSS/JS (lưu kèm file HTML đã trỏ sang CSS/JS tải về để mở offline) và xem source của trang.
- **Bài 04 - Quản lý phòng vé:** lấy danh sách phim từ betacinemas.vn bằng HtmlAgilityPack, lưu ra `phim_betacine.json`. Bấm vào ảnh/tên hoặc nút **Chi tiết** để mở hộp thoại chi tiết: chương trình tải thêm trang `chi-tiet-phim.htm?gf=...` của từng phim để lấy mô tả, đạo diễn, diễn viên, thể loại, thời lượng, ngôn ngữ, ngày khởi chiếu, độ tuổi, trailer. Trong hộp thoại bấm **CHỌN PHIM & ĐẶT VÉ** để đưa phim sang phần đặt vé, sau đó nhập họ tên/số điện thoại/loại ghế/số lượng vé để tính tiền và đặt vé.
- **Bài 07 - Hôm nay ăn gì?:** đăng ký/đăng nhập với API local `Lab04_Bai07/Api` (tự viết bằng ASP.NET Core). Form đăng ký có thêm ngày sinh. Xem món ăn của mình và của cộng đồng (có phân trang), thêm/xóa món, random món. Ảnh món ăn lấy lại từ bài Lab03.

## Chạy API Bài 07

Bài 07 không xài API `nt106.uitiot.vn` nữa mà chạy API riêng ở máy. Khi mở form Bài 07, app sẽ tự chạy API local; không cần mở terminal riêng. Nếu muốn chạy tay (hoặc app báo không khởi động được) thì chạy:

```bash
dotnet run --project Lab04_Bai07/Api
```

API chạy ở `http://localhost:5080`, dữ liệu lưu trong `Lab04_Bai07/Api/bin/Debug/net10.0/App_Data/bai07-data.json`. Có sẵn tài khoản demo `demo` / `123456`; muốn đổi chỗ lưu dữ liệu thì set biến môi trường `BAI07_DATA_PATH`. Muốn đổi port thì set `BAI07_API_URL` cho API và `NT106_API_BASE` cho app.

## Chạy app

Cần Windows với .NET 10 SDK. Bài 03 xài WebView2 nên máy cần có WebView2 Runtime (máy nào cài Edge mới thì thường có sẵn).

```bash
dotnet build NT106.R14.1-Lab04-Nhom4.slnx
dotnet run --project NT106.R14.1-Lab04-Nhom4.csproj
```

Không thì mở `NT106.R14.1-Lab04-Nhom4.slnx` bằng Visual Studio rồi F5. Muốn chạy riêng bài nào thì Set as Startup Project cho project đó.

## Lưu ý

- Bài 04 cần mạng. Bài 07 dùng API local; app tự chạy `Lab04_Bai07/Api` khi mở Bài 07, nếu không được thì chạy tay theo hướng dẫn ở trên.
- Ảnh trong `Lab04_Bai07/hinh-anh` là lấy từ Lab03, không phải ảnh tự làm.
- Code ưu tiên dễ đọc, chỗ nào hơi lủng củng thì thông cảm.
