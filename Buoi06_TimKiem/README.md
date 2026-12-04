# Buổi 06 - Tìm kiếm

Họ tên: Nguyễn Thị Minh Huệ · MSV: 12425030

## Bài đã làm
Bài 1, 2, 3, 4, 5, 6

## Cách chạy
```
dotnet run --project Buoi01_DeQuy
```

## Kết quả chạy
=====Bài 1=====
--- DANH BẠ NGƯỜI DÙNG ---
1. Tên: An                 | SĐT: 0912345678
2. Tên: Bình               | SĐT: 0905112233
3. Tên: Cường              | SĐT: 0987654321
Nhập từ khóa tìm tuần tự: A
Tìm thấy tại vị trí 1: An - 0912345678
Nhập tên cần tìm nhị phân: Bình
Đã sắp xếp danh bạ theo tên người dùng.
Tìm thấy (Binary Search): Bình - SĐT: 0905112233

--- DANH BẠ NGƯỜI DÙNG ---
1. Tên: An                 | SĐT: 0912345678
2. Tên: Bình               | SĐT: 0905112233
3. Tên: Cường              | SĐT: 0987654321

=====Bài 2=====
--- Danh sách SV trên cây BST (theo MaSV tăng dần) ---
Mã: SV01       | Tên: Nguyễn Bình          | ĐTB: 6,50
Mã: SV02       | Tên: Phạm Dũng            | ĐTB: 7,40
Mã: SV03       | Tên: Trần An              | ĐTB: 8,20
Mã: SV04       | Tên: Lê Châu              | ĐTB: 9,00
Nhập MaSV cần tìm trên cây: SV04
Tìm thấy: Lê Châu - ĐTB: 9
Nhập MaSV cần xóa khỏi cây: SV02
--- Cây BST sau khi xóa ---
Mã: SV01       | Tên: Nguyễn Bình          | ĐTB: 6,50
Mã: SV03       | Tên: Trần An              | ĐTB: 8,20
Mã: SV04       | Tên: Lê Châu              | ĐTB: 9,00

=====Bài 3 & 5=====
Nhập số lượng phần tử mảng: 3
arr[0] = 7
arr[1] = 6
arr[2] = 9
Mảng sau sắp xếp tăng dần: 6 7 9
Nhập giá trị X cần tìm: 1
Linear Search index: -1
Binary Search index: -1

=====Bài 4 & 6=====
--- DANH SÁCH BAN ĐẦU ---
SV04       | Lê Châu              | KTPM2      | 03/01/2006   | Hải Dương       | ĐTB: 9,00
SV03       | Trần An              | KTPM1      | 12/04/2006   | Hưng Yên        | ĐTB: 8,20
SV02       | Phạm Dũng            | KTPM2      | 18/07/2006   | Nam Định        | ĐTB: 7,40
SV01       | Nguyễn Bình          | KTPM1      | 25/09/2006   | Hà Nội          | ĐTB: 6,50

--- SINH VIÊN CÓ ĐIỂM TB > 7 ---
SV04       | Lê Châu              | KTPM2      | 03/01/2006   | Hải Dương       | ĐTB: 9,00
SV03       | Trần An              | KTPM1      | 12/04/2006   | Hưng Yên        | ĐTB: 8,20
SV02       | Phạm Dũng            | KTPM2      | 18/07/2006   | Nam Định        | ĐTB: 7,40

--- SẮP XẾP THEO TÊN ---
SV04       | Lê Châu              | KTPM2      | 03/01/2006   | Hải Dương       | ĐTB: 9,00
SV01       | Nguyễn Bình          | KTPM1      | 25/09/2006   | Hà Nội          | ĐTB: 6,50
SV02       | Phạm Dũng            | KTPM2      | 18/07/2006   | Nam Định        | ĐTB: 7,40
SV03       | Trần An              | KTPM1      | 12/04/2006   | Hưng Yên        | ĐTB: 8,20

--- SẮP XẾP THEO MaSV TĂNG DẦN ---
SV01       | Nguyễn Bình          | KTPM1      | 25/09/2006   | Hà Nội          | ĐTB: 6,50
SV02       | Phạm Dũng            | KTPM2      | 18/07/2006   | Nam Định        | ĐTB: 7,40
SV03       | Trần An              | KTPM1      | 12/04/2006   | Hưng Yên        | ĐTB: 8,20
SV04       | Lê Châu              | KTPM2      | 03/01/2006   | Hải Dương       | ĐTB: 9,00

--- SẮP XẾP THEO DiemTB GIẢM DẦN ---
SV04       | Lê Châu              | KTPM2      | 03/01/2006   | Hải Dương       | ĐTB: 9,00
SV03       | Trần An              | KTPM1      | 12/04/2006   | Hưng Yên        | ĐTB: 8,20
SV02       | Phạm Dũng            | KTPM2      | 18/07/2006   | Nam Định        | ĐTB: 7,40
SV01       | Nguyễn Bình          | KTPM1      | 25/09/2006   | Hà Nội          | ĐTB: 6,50

Nhập MaSV cần tìm nhanh trên BST xây từ danh sách: SV01
SV01       | Nguyễn Bình          | KTPM1      | 25/09/2006   | Hà Nội          | ĐTB: 6,50
