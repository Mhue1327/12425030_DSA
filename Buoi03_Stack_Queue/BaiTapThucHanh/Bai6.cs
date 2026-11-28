using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapThucHanh
{
    class Bai6_HeThongIn
    {
        static Queue<string> hangDoiIn = new Queue<string>();

        static void ThemYeuCauIn()
        {
            Console.Write("Nhập tên tài liệu cần in: ");
            string tenTaiLieu = Console.ReadLine()?.Trim() ?? "";
            if (!string.IsNullOrEmpty(tenTaiLieu))
            {
                hangDoiIn.Enqueue(tenTaiLieu);
                Console.WriteLine($"Đã thêm '{tenTaiLieu}' vào hàng đợi in.");
            }
        }

        static void XuLyYeuCauIn()
        {
            if (hangDoiIn.Count > 0)
            {
                string taiLieu = hangDoiIn.Dequeue();
                Console.WriteLine($"Đang in tài liệu: {taiLieu}");
            }
            else
            {
                Console.WriteLine("Không có yêu cầu in nào!");
            }
        }

        static void HienThiDanhSach()
        {
            Console.WriteLine("--- DANH SÁCH YÊU CẦU IN ĐANG CHỜ ---");
            if (hangDoiIn.Count == 0)
            {
                Console.WriteLine("(Trống)");
                return;
            }
            int stt = 1;
            foreach (string item in hangDoiIn)
            {
                Console.WriteLine($"{stt++}. {item}");
            }
        }

        public static void Chay()
        {
            hangDoiIn.Clear();
            while (true)
            {
                Console.WriteLine("\n=== MÔ PHỎNG HỆ THỐNG IN (FIFO) ===");
                Console.WriteLine("1. Thêm yêu cầu in mới");
                Console.WriteLine("2. Xử lý (in) một yêu cầu");
                Console.WriteLine("3. Hiển thị danh sách yêu cầu còn lại");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine()?.Trim();

                switch (chon)
                {
                    case "1":
                        ThemYeuCauIn();
                        break;
                    case "2":
                        XuLyYeuCauIn();
                        break;
                    case "3":
                        HienThiDanhSach();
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
