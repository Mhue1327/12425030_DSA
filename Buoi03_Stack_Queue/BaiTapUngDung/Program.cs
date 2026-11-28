using System.Text;

namespace BaiTapUngDung
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("   CHƯƠNG TRÌNH THỰC HÀNH STACK & QUEUE (C#)");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Bài 1: Kiểm tra tính đúng đắn của biểu thức");
                Console.WriteLine("2. Bài 2: Mô phỏng lịch sử trình duyệt web");
                Console.WriteLine("3. Bài 3: Mô phỏng Function Call Stack");
                Console.WriteLine("4. Bài 4: Mô phỏng hệ thống in ấn (FIFO)");
                Console.WriteLine("5. Bài 5: Mô phỏng đường truyền dữ liệu");
                Console.WriteLine("6. Bài 6: Mô phỏng hàng đợi ngân hàng / dịch vụ");
                Console.WriteLine("0. Thoát chương trình");
                Console.WriteLine("--------------------------------------------------");
                Console.Write("Chọn bài tập (0-6): ");

                string chon = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (chon)
                {
                    case "1":
                        Bai1_KiemTraBieuThuc.Chay();
                        break;
                    case "2":
                        Bai2_TrinhDuyetWeb.Chay();
                        break;
                    case "3":
                        Bai3_CallStack.Chay();
                        break;
                    case "4":
                        Bai4_HeThongInAn.Chay();
                        break;
                    case "5":
                        Bai5_DuongTruyenDuLieu.Chay();
                        break;
                    case "6":
                        Bai6_NganHang.Chay();
                        break;
                    case "0":
                        Console.WriteLine("Tạm biệt!");
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }

                Console.WriteLine("\nNhấn phím bất kỳ để quay lại menu...");
                Console.ReadKey(true);
            }
        }
    }
}