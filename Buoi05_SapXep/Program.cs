using System.Text;

namespace Buoi05_SapXep
{
    class Program
    {
        // =====================================================================
        // BÀI TẬP 1: Sắp xếp điểm trung bình từ cao xuống thấp (Selection Sort)
        // =====================================================================
        static void SapXepTheoDiemTBGiamDan(List<SinhVien> ds)
        {
            int n = ds.Count;
            for (int i = 0; i < n - 1; i++)
            {
                int maxIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (ds[j].DiemTrungBinh > ds[maxIdx].DiemTrungBinh)
                    {
                        maxIdx = j;
                    }
                }

                if (maxIdx != i)
                {
                    SinhVien temp = ds[i];
                    ds[i] = ds[maxIdx];
                    ds[maxIdx] = temp;
                }
            }
        }

        // =====================================================================
        // BÀI TẬP 2: Sắp xếp theo họ tên sinh viên (Bubble Sort + CompareTo)
        // =====================================================================
        static void SapXepTheoHoTen(List<SinhVien> ds)
        {
            int n = ds.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    // CompareTo > 0 nghĩa là tên ở vị trí j đứng sau tên ở vị trí j + 1
                    if (string.Compare(ds[j].HoTen, ds[j + 1].HoTen, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        SinhVien temp = ds[j];
                        ds[j] = ds[j + 1];
                        ds[j + 1] = temp;
                    }
                }
            }
        }

        static void InDanhSach(List<SinhVien> ds, string tieuDe)
        {
            Console.WriteLine($"\n--- {tieuDe} ---");
            Console.WriteLine($"{"Mã SV",-10} | {"Họ và tên",-22} | {"Môn 1",5} | {"Môn 2",5} | {"Môn 3",5} | {"Điểm TB"}");
            Console.WriteLine(new string('-', 76));
            foreach (var sv in ds)
            {
                sv.HienThi();
            }
        }

        static SinhVien NhapMotSinhVien()
        {
            Console.Write("Nhập mã sinh viên: ");
            string ma = Console.ReadLine();

            Console.Write("Nhập họ tên sinh viên: ");
            string ten = Console.ReadLine();

            Console.Write("Nhập điểm môn 1: ");
            double d1 = double.Parse(Console.ReadLine());

            Console.Write("Nhập điểm môn 2: ");
            double d2 = double.Parse(Console.ReadLine());

            Console.Write("Nhập điểm môn 3: ");
            double d3 = double.Parse(Console.ReadLine());

            return new SinhVien(ma, ten, d1, d2, d3);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Khởi tạo sẵn một số sinh viên mẫu để tiện test nhanh
            List<SinhVien> danhSach = new List<SinhVien>
            {
                new SinhVien("SV01", "Trần Minh Anh", 8.0, 7.5, 8.5),
                new SinhVien("SV02", "Nguyễn Văn Bình", 9.0, 8.5, 9.0),
                new SinhVien("SV03", "Lê Thị Châu", 6.5, 7.0, 6.0),
                new SinhVien("SV04", "Phạm Quốc Dũng", 8.5, 8.0, 7.5)
            };

            int chon;
            do
            {
                Console.WriteLine("\n=============================================");
                Console.WriteLine("      CHƯƠNG TRÌNH QUẢN LÝ & SẮP XẾP SV      ");
                Console.WriteLine("=============================================");
                Console.WriteLine("1. Xem danh sách sinh viên hiện tại");
                Console.WriteLine("2. Thêm sinh viên mới");
                Console.WriteLine("3. [Bài 1] Sắp xếp điểm trung bình giảm dần");
                Console.WriteLine("4. [Bài 2] Sắp xếp theo họ tên (A -> Z)");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                    chon = -1;

                switch (chon)
                {
                    case 1:
                        InDanhSach(danhSach, "DANH SÁCH SINH VIÊN");
                        break;

                    case 2:
                        danhSach.Add(NhapMotSinhVien());
                        Console.WriteLine("Đã thêm sinh viên thành công!");
                        break;

                    case 3:
                        SapXepTheoDiemTBGiamDan(danhSach);
                        InDanhSach(danhSach, "DANH SÁCH SAU KHI SẮP XẾP ĐIỂM TB GIẢM DẦN");
                        break;

                    case 4:
                        SapXepTheoHoTen(danhSach);
                        InDanhSach(danhSach, "DANH SÁCH SAU KHI SẮP XẾP THEO HỌ TÊN");
                        break;

                    case 0:
                        Console.WriteLine("Thoát chương trình.");
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            } while (chon != 0);
        }
    }
}
