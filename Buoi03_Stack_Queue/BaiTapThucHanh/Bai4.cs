using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapThucHanh
{
    class Bai4_TrinhDuyet
    {
        static Stack<string> backStack = new Stack<string>();
        static Stack<string> forwardStack = new Stack<string>();
        static string currentPage = "";

        static void Visit(string url)
        {
            if (!string.IsNullOrEmpty(currentPage))
            {
                backStack.Push(currentPage);
            }
            currentPage = url;
            forwardStack.Clear();
            Console.WriteLine($"Đang truy cập: {currentPage}");
        }

        static void Back()
        {
            if (backStack.Count > 0)
            {
                if (!string.IsNullOrEmpty(currentPage))
                {
                    forwardStack.Push(currentPage);
                }
                currentPage = backStack.Pop();
                Console.WriteLine($"Quay lại: {currentPage}");
            }
            else
            {
                Console.WriteLine("Không thể quay lại!");
            }
        }

        static void Forward()
        {
            if (forwardStack.Count > 0)
            {
                if (!string.IsNullOrEmpty(currentPage))
                {
                    backStack.Push(currentPage);
                }
                currentPage = forwardStack.Pop();
                Console.WriteLine($"Tiến lên: {currentPage}");
            }
            else
            {
                Console.WriteLine("Không thể tiến lên!");
            }
        }

        static void ShowCurrentPage()
        {
            if (string.IsNullOrEmpty(currentPage))
                Console.WriteLine("Chưa truy cập trang nào.");
            else
                Console.WriteLine($"Trang hiện tại: {currentPage}");
        }

        public static void Chay()
        {
            backStack.Clear();
            forwardStack.Clear();
            currentPage = "";

            while (true)
            {
                Console.WriteLine("\n=== MÔ PHỎNG LỊCH SỬ TRÌNH DUYỆT ===");
                Console.WriteLine("1. Truy cập trang mới");
                Console.WriteLine("2. Quay lại");
                Console.WriteLine("3. Tiến lên");
                Console.WriteLine("4. Hiển thị trang hiện tại");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn: ");
                string chon = Console.ReadLine()?.Trim();

                switch (chon)
                {
                    case "1":
                        Console.Write("Nhập URL: ");
                        string url = Console.ReadLine()?.Trim() ?? "";
                        Visit(url);
                        break;
                    case "2":
                        Back();
                        break;
                    case "3":
                        Forward();
                        break;
                    case "4":
                        ShowCurrentPage();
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
