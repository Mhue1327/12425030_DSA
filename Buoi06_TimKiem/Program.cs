using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi06_TimKiem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            PhonebookManager phonebook = new PhonebookManager();
            StudentBstManager bstSv = new StudentBstManager();

            List<SinhVien> dsSinhVien = new List<SinhVien>
            {
                new SinhVien("SV03", "Trần An", 8.2, "12/04/2006", "Hưng Yên", "KTPM1"),
                new SinhVien("SV01", "Nguyễn Bình", 6.5, "25/09/2006", "Hà Nội", "KTPM1"),
                new SinhVien("SV04", "Lê Châu", 9.0, "03/01/2006", "Hải Dương", "KTPM2"),
                new SinhVien("SV02", "Phạm Dũng", 7.4, "18/07/2006", "Nam Định", "KTPM2")
            };

            foreach (var sv in dsSinhVien)
                bstSv.Insert(sv);

            int choice;
            do
            {
                Console.WriteLine("\n==========================================================");
                Console.WriteLine("       TỔNG HỢP BÀI TẬP CTDL & GIẢI THUẬT (C# CONSOLE)    ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. [Bài 1 - 8.9.2] Quản lý danh bạ (Tìm tuần tự / Nhị phân)");
                Console.WriteLine("2. [Bài 2 - 8.9.2] Quản lý SV bằng cây BST (Thêm/Xóa/Duyệt)");
                Console.WriteLine("3. [Bài 3 & 5 - 5.3] Sắp xếp mảng int & Tìm kiếm");
                Console.WriteLine("4. [Bài 4 & 6 - 5.3] Danh sách SV: Sắp xếp, ĐTB > 7, BST");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn bài tập: ");

                if (!int.TryParse(Console.ReadLine(), out choice)) choice = -1;

                switch (choice)
                {
                    case 1:
                        phonebook.HienThi();
                        Console.Write("Nhập từ khóa tìm tuần tự: ");
                        phonebook.TimKiemTuanTu(Console.ReadLine());
                        Console.Write("Nhập tên cần tìm nhị phân: ");
                        phonebook.TimKiemNhiPhanTheoTen(Console.ReadLine());
                        phonebook.HienThi();
                        break;

                    case 2:
                        Console.WriteLine("\n--- Danh sách SV trên cây BST (theo MaSV tăng dần) ---");
                        bstSv.InTangDanTheoMaSV(bstSv.Root);
                        Console.Write("Nhập MaSV cần tìm trên cây: ");
                        var found = bstSv.Search(Console.ReadLine());
                        Console.WriteLine(found != null ? $"Tìm thấy: {found.Ten} - ĐTB: {found.DiemTB}" : "Không tìm thấy.");
                        Console.Write("Nhập MaSV cần xóa khỏi cây: ");
                        bstSv.Delete(Console.ReadLine());
                        Console.WriteLine("--- Cây BST sau khi xóa ---");
                        bstSv.InTangDanTheoMaSV(bstSv.Root);
                        break;

                    case 3:
                        Console.Write("Nhập số lượng phần tử mảng: ");
                        int n = int.Parse(Console.ReadLine());
                        int[] arr = new int[n];
                        for (int i = 0; i < n; i++)
                        {
                            Console.Write($"arr[{i}] = ");
                            arr[i] = int.Parse(Console.ReadLine());
                        }
                        ArrayAndStudentSortSearch.BubbleSortTangDan(arr);
                        Console.WriteLine("Mảng sau sắp xếp tăng dần: " + string.Join(" ", arr));
                        Console.Write("Nhập giá trị X cần tìm: ");
                        int x = int.Parse(Console.ReadLine());
                        Console.WriteLine("Linear Search index: " + ArrayAndStudentSortSearch.LinearSearch(arr, x));
                        Console.WriteLine("Binary Search index: " + ArrayAndStudentSortSearch.BinarySearch(arr, x));
                        break;

                    case 4:
                        ArrayAndStudentSortSearch.InDanhSachSV(dsSinhVien, "DANH SÁCH BAN ĐẦU");
                        ArrayAndStudentSortSearch.InSinhVienDiemTren7(dsSinhVien);

                        ArrayAndStudentSortSearch.SapXepSVTheoTen(dsSinhVien);
                        ArrayAndStudentSortSearch.InDanhSachSV(dsSinhVien, "SẮP XẾP THEO TÊN");

                        ArrayAndStudentSortSearch.SapXepSVTheoMaTangDan(dsSinhVien);
                        ArrayAndStudentSortSearch.InDanhSachSV(dsSinhVien, "SẮP XẾP THEO MaSV TĂNG DẦN");

                        ArrayAndStudentSortSearch.SapXepSVTheoDiemGiamDan(dsSinhVien);
                        ArrayAndStudentSortSearch.InDanhSachSV(dsSinhVien, "SẮP XẾP THEO DiemTB GIẢM DẦN");

                        var builtBst = ArrayAndStudentSortSearch.BuildBstFromList(dsSinhVien);
                        Console.Write("\nNhập MaSV cần tìm nhanh trên BST xây từ danh sách: ");
                        var svFound = builtBst.Search(Console.ReadLine());
                        if (svFound != null) svFound.InThongTin();
                        else Console.WriteLine("Không tìm thấy sinh viên.");
                        break;

                    case 0:
                        Console.WriteLine("Tạm biệt!");
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            } while (choice != 0);
        }
    }
}
