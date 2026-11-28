using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapThucHanh
{
    class Bai7_DuongTruyen
    {
        static Queue<string> duongTruyen = new Queue<string>();

        static void GuiDuLieu()
        {
            Console.Write("Nhập gói dữ liệu cần gửi: ");
            string goiTin = Console.ReadLine()?.Trim() ?? "";
            if (!string.IsNullOrEmpty(goiTin))
            {
                duongTruyen.Enqueue(goiTin);
                Console.WriteLine($"Đã gửi gói dữ liệu: {goiTin}");
            }
        }

        static void NhanDuLieu()
        {
            if (duongTruyen.Count > 0)
            {
                string goiTin = duongTruyen.Dequeue();
                Console.WriteLine($"Đã nhận và xử lý gói dữ liệu: {goiTin}");
            }
            else
            {
                Console.WriteLine("Không có dữ liệu để nhận!");
            }
        }

        static void HienThiDuLieu()
        {
            Console.WriteLine("--- CÁC GÓI DỮ LIỆU CÒN TRONG HÀNG ĐỢI ---");
            if (duongTruyen.Count == 0)
            {
                Console.WriteLine("(Trống)");
                return;
            }
            foreach (string packet in duongTruyen)
            {
                Console.WriteLine($"- {packet}");
            }
        }

        public static void Chay()
        {
            duongTruyen.Clear();
            while (true)
            {
                Console.WriteLine("\n=== MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU ===");
                Console.WriteLine("1. Gửi dữ liệu");
                Console.WriteLine("2. Nhận dữ liệu");
                Console.WriteLine("3. Hiển thị danh sách gói dữ liệu đang chờ");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine()?.Trim();

                switch (chon)
                {
                    case "1":
                        GuiDuLieu();
                        break;
                    case "2":
                        NhanDuLieu();
                        break;
                    case "3":
                        HienThiDuLieu();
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
