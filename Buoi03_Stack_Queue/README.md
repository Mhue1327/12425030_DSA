# Buổi 03 – Stack_Queue

Họ tên: Nguyễn Thị Minh Huệ · MSV: 12425030

## Bài đã làm
Bài 1, 2, 3, 4, 5, 6
Bài 4, 5, 6, 7, 8, 9, 10, 11

## Cách chạy
```
dotnet run --project Buoi01_DeQuy
```

## Kết quả chạy

===BaiTapUngDung===

1. Bài 1: Kiểm tra tính đúng đắn của biểu thức
Nhập biểu thức cần kiểm tra (hoặc Enter để dùng mẫu):
Biểu thức '{[a + b] * (c - d)}': Hợp lệ
Biểu thức '((a + b] * c)': Không hợp lệ

2. Bài 2: Mô phỏng lịch sử trình duyệt web
Truy cập: google.com -> Đang ở: [google.com]
Truy cập: github.com -> Đang ở: [github.com]
Truy cập: stackoverflow.com -> Đang ở: [stackoverflow.com]
Nhấn Back -> Đang ở: [github.com]
Nhấn Back -> Đang ở: [google.com]
Nhấn Forward -> Đang ở: [github.com]
Truy cập: microsoft.com -> Đang ở: [microsoft.com]
[!] Không thể chuyển tiếp (Forward stack trống).

3. Bài 3: Mô phỏng Function Call Stack
--> Gọi hàm: Main(args) [Return: OS_Exit]
   Trạng thái Call Stack hiện tại (Từ đỉnh xuống đáy):
   | Main(args) [Return: OS_Exit]

--> Gọi hàm: TinhTong(a=5, b=10) [Return: Main:Line12]
   Trạng thái Call Stack hiện tại (Từ đỉnh xuống đáy):
   | TinhTong(a=5, b=10) [Return: Main:Line12]
   | Main(args) [Return: OS_Exit]

--> Gọi hàm: KiemTraSoDuong(x=5) [Return: TinhTong:Line4]
   Trạng thái Call Stack hiện tại (Từ đỉnh xuống đáy):
   | KiemTraSoDuong(x=5) [Return: TinhTong:Line4]
   | TinhTong(a=5, b=10) [Return: Main:Line12]
   | Main(args) [Return: OS_Exit]

<-- Kết thúc hàm: KiemTraSoDuong, trả về TinhTong:Line4
   Trạng thái Call Stack hiện tại (Từ đỉnh xuống đáy):
   | TinhTong(a=5, b=10) [Return: Main:Line12]
   | Main(args) [Return: OS_Exit]

<-- Kết thúc hàm: TinhTong, trả về Main:Line12
   Trạng thái Call Stack hiện tại (Từ đỉnh xuống đáy):
   | Main(args) [Return: OS_Exit]

<-- Kết thúc hàm: Main, trả về OS_Exit
   Trạng thái Call Stack hiện tại (Từ đỉnh xuống đáy):
   (Rỗng)

4. Bài 4: Mô phỏng hệ thống in ấn (FIFO)
--- NHẬN YÊU CẦU IN ---
Đã thêm 'BaoCao_TaiChinh.pdf' vào hàng đợi.
Đã thêm 'HopDong_LaoDong.docx' vào hàng đợi.
Đã thêm 'HinhAnh_SuKien.png' vào hàng đợi.

--- TIẾN HÀNH IN ẤN (FIFO) ---
Đang in tài liệu: BaoCao_TaiChinh.pdf (Còn lại trong hàng đợi: 2)
Đang in tài liệu: HopDong_LaoDong.docx (Còn lại trong hàng đợi: 1)
Đang in tài liệu: HinhAnh_SuKien.png (Còn lại trong hàng đợi: 0)
Đã in xong tất cả tài liệu!

5. Bài 5: Mô phỏng đường truyền dữ liệu
[Gửi] Đã đưa Gói tin #1 vào đường truyền.
[Gửi] Đã đưa Gói tin #2 vào đường truyền.
[Gửi] Đã đưa Gói tin #3 vào đường truyền.
[Gửi] Đã đưa Gói tin #4 vào đường truyền.
[Gửi] Đã đưa Gói tin #5 vào đường truyền.

--- BỘ ĐỊNH TUYẾN XỬ LÝ GÓI TIN ---
[Lỗi] Gói tin #1 bị hỏng do nhiễu mạng (Trễ: 472ms) -> Yêu cầu gửi lại!
[Lỗi] Gói tin #2 bị hỏng do nhiễu mạng (Trễ: 693ms) -> Yêu cầu gửi lại!
[Nhận thành công] Gói tin #3: 'Dữ liệu khối #3' (Độ trễ: 420ms)
[Lỗi] Gói tin #4 bị hỏng do nhiễu mạng (Trễ: 643ms) -> Yêu cầu gửi lại!
[Nhận thành công] Gói tin #5: 'Dữ liệu khối #5' (Độ trễ: 553ms)

6. Bài 6: Mô phỏng hàng đợi ngân hàng / dịch vụ
=== QUẢN LÝ HÀNG ĐỢI NGÂN HÀNG ===
1. Khách hàng mới lấy số (Enqueue)
2. Nhân viên gọi khách tiếp theo (Dequeue)
3. Xem danh sách khách đang chờ
0. Quay lại menu chính
Chọn chức năng: 3
--- TRẠNG THÁI HÀNG ĐỢI (Đang chờ: 0 khách) ---
(Trống)

=== QUẢN LÝ HÀNG ĐỢI NGÂN HÀNG ===
1. Khách hàng mới lấy số (Enqueue)
2. Nhân viên gọi khách tiếp theo (Dequeue)
3. Xem danh sách khách đang chờ
0. Quay lại menu chính
Chọn chức năng: 2
-> Hiện không có khách hàng nào đang chờ.

=== QUẢN LÝ HÀNG ĐỢI NGÂN HÀNG ===
1. Khách hàng mới lấy số (Enqueue)
2. Nhân viên gọi khách tiếp theo (Dequeue)
3. Xem danh sách khách đang chờ
0. Quay lại menu chính
Chọn chức năng: 1
Nhập tên khách hàng: Nguyễn Minh Huệ
Nhập loại dịch vụ (Gửi tiền / Rút tiền / Mở thẻ): Gửi tiền
-> Đã xếp hàng: [STT: 001] Nguyễn Minh Huệ - Dịch vụ: Gửi tiền (Đến lúc: 21:49:12)

===BaiTapThucHanh===

4.  Bài 4: Mô phỏng Lịch sử trình duyệt web
=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 1
Nhập URL: https://github.com
Đang truy cập: https://github.com

=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===
1. Truy cập trang mới
2. Quay lại
3. Tiến lên
4. Hiển thị trang hiện tại
0. Thoát
Chọn: 4
Trang hiện tại: https://github.com

5.  Bài 5: Kiểm tra chuỗi ngoặc () đúng
Nhập chuỗi chỉ chứa ký tự '(' và ')': ()
Xâu đúng

6.  Bài 6: Mô phỏng hệ thống in
=== MÔ PHỎNG HỆ THỐNG IN (FIFO) ===
1. Thêm yêu cầu in mới
2. Xử lý (in) một yêu cầu
3. Hiển thị danh sách yêu cầu còn lại
0. Thoát
Chọn: 1
Nhập tên tài liệu cần in: Giáo trình Cơ sở dữ liệu
Đã thêm 'Giáo trình Cơ sở dữ liệu' vào hàng đợi in.

7.  Bài 7: Mô phỏng đường truyền dữ liệu
=== MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU ===
1. Gửi dữ liệu
2. Nhận dữ liệu
3. Hiển thị danh sách gói dữ liệu đang chờ
0. Thoát
Chọn: 1
Nhập gói dữ liệu cần gửi: Tin nhắn với mẹ
Đã gửi gói dữ liệu: Tin nhắn với mẹ

8.  Bài 8: Mô phỏng Dịch vụ Khách hàng
=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG / NGÂN HÀNG ===
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng đang chờ
0. Thoát
Chọn: 1
Nhập tên hoặc số thứ tự khách hàng: 01
Đã thêm khách hàng '01' vào hàng đợi.

=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG / NGÂN HÀNG ===
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng đang chờ
0. Thoát
Chọn: 1
Nhập tên hoặc số thứ tự khách hàng: 02
Đã thêm khách hàng '02' vào hàng đợi.

=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG / NGÂN HÀNG ===
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng đang chờ
0. Thoát
Chọn: 1
Nhập tên hoặc số thứ tự khách hàng: 03
Đã thêm khách hàng '03' vào hàng đợi.

=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG / NGÂN HÀNG ===
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng đang chờ
0. Thoát
Chọn: 3
--- DANH SÁCH KHÁCH HÀNG ĐANG CHỜ ---
1. 01
2. 02
3. 03

=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG / NGÂN HÀNG ===
1. Thêm khách hàng mới vào hàng đợi
2. Phục vụ khách hàng
3. Hiển thị danh sách khách hàng đang chờ
0. Thoát
Chọn: 2
Đang phục vụ khách hàng: 01

9.  Bài 9: Tính giá trị của biểu thức hậu tố
Ví dụ biểu thức hậu tố (cách nhau bởi dấu cách): 3 4 2 * +
Nhập biểu thức hậu tố: 3 6 9 / +
Giá trị của biểu thức là: 3,6666666666666665

10.  Bài 10: Kiểm tra tính hợp lệ của biểu thức trung tố
Nhập biểu thức toán học trung tố: 2 * 6 + 5
Biểu thức hợp lệ

11.  Bài 11: Tính giá trị biểu thức trung tố
Nhập biểu thức trung tố (ví dụ: 3 + (2 * 4)): 5 / 2 ( 3 + 6 )
Lỗi: Biểu thức trung tố không hợp lệ!
