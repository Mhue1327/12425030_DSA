using System.Text;

namespace BaiTapThucHanh
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=======================================================");
                Console.WriteLine("   3.3. BÀI TẬP TỰ THỰC HÀNH - STACK & QUEUE (C#)");
                Console.WriteLine("=======================================================");
                Console.WriteLine("4.  Bài 4: Mô phỏng Lịch sử trình duyệt web");
                Console.WriteLine("5.  Bài 5: Kiểm tra chuỗi ngoặc () đúng");
                Console.WriteLine("6.  Bài 6: Mô phỏng hệ thống in");
                Console.WriteLine("7.  Bài 7: Mô phỏng đường truyền dữ liệu");
                Console.WriteLine("8.  Bài 8: Mô phỏng Dịch vụ Khách hàng");
                Console.WriteLine("9.  Bài 9: Tính giá trị của biểu thức hậu tố");
                Console.WriteLine("10. Bài 10: Kiểm tra tính hợp lệ của biểu thức trung tố");
                Console.WriteLine("11. Bài 11: Tính giá trị biểu thức trung tố");
                Console.WriteLine("0.  Thoát");
                Console.WriteLine("-------------------------------------------------------");
                Console.Write("Chọn bài (4-11, hoặc 0 để thoát): ");

                string chon = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (chon)
                {
                    case "4":
                        Bai4_TrinhDuyet.Chay();
                        break;
                    case "5":
                        Bai5_KiemTraNgoac.Chay();
                        break;
                    case "6":
                        Bai6_HeThongIn.Chay();
                        break;
                    case "7":
                        Bai7_DuongTruyen.Chay();
                        break;
                    case "8":
                        Bai8_DichVuKhachHang.Chay();
                        break;
                    case "9":
                        Bai9_TinhHauTo.Chay();
                        break;
                    case "10":
                        Bai10_KiemTraTrungTo.Chay();
                        break;
                    case "11":
                        Bai11_TinhTrungTo.Chay();
                        break;
                    case "0":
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