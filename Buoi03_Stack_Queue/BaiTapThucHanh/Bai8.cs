using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapThucHanh
{
    class Bai8_DichVuKhachHang
    {
        static Queue<string> hangDoiKhach = new Queue<string>();

        static void ThemKhachHang()
        {
            Console.Write("Nhập tên hoặc số thứ tự khách hàng: ");
            string khach = Console.ReadLine()?.Trim() ?? "";
            if (!string.IsNullOrEmpty(khach))
            {
                hangDoiKhach.Enqueue(khach);
                Console.WriteLine($"Đã thêm khách hàng '{khach}' vào hàng đợi.");
            }
        }

        static void PhucVuKhachHang()
        {
            if (hangDoiKhach.Count > 0)
            {
                string khach = hangDoiKhach.Dequeue();
                Console.WriteLine($"Đang phục vụ khách hàng: {khach}");
            }
            else
            {
                Console.WriteLine("Không có khách hàng nào trong hàng đợi!");
            }
        }

        static void HienThiDanhSachKhach()
        {
            Console.WriteLine("--- DANH SÁCH KHÁCH HÀNG ĐANG CHỜ ---");
            if (hangDoiKhach.Count == 0)
            {
                Console.WriteLine("(Trống)");
                return;
            }
            int stt = 1;
            foreach (string kh in hangDoiKhach)
            {
                Console.WriteLine($"{stt++}. {kh}");
            }
        }

        public static void Chay()
        {
            hangDoiKhach.Clear();
            while (true)
            {
                Console.WriteLine("\n=== MÔ PHỎNG DỊCH VỤ KHÁCH HÀNG / NGÂN HÀNG ===");
                Console.WriteLine("1. Thêm khách hàng mới vào hàng đợi");
                Console.WriteLine("2. Phục vụ khách hàng");
                Console.WriteLine("3. Hiển thị danh sách khách hàng đang chờ");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine()?.Trim();

                switch (chon)
                {
                    case "1":
                        ThemKhachHang();
                        break;
                    case "2":
                        PhucVuKhachHang();
                        break;
                    case "3":
                        HienThiDanhSachKhach();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }
    }
}
