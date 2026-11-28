using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapUngDung
{
    class KhachHang
    {
        public int SoThuTu { get; set; }
        public string Ten { get; set; }
        public DateTime ThoiGianDen { get; set; }
        public string LoaiDichVu { get; set; }

        public KhachHang(int stt, string ten, string loaiDichVu)
        {
            SoThuTu = stt;
            Ten = ten;
            LoaiDichVu = loaiDichVu;
            ThoiGianDen = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[STT: {SoThuTu:D3}] {Ten} - Dịch vụ: {LoaiDichVu} (Đến lúc: {ThoiGianDen:HH:mm:ss})";
        }
    }

    class Bai6_NganHang
    {
        public static void Chay()
        {
            Queue<KhachHang> hangDoiKH = new Queue<KhachHang>();
            int demSTT = 1;

            while (true)
            {
                Console.WriteLine("\n=== QUẢN LÝ HÀNG ĐỢI NGÂN HÀNG ===");
                Console.WriteLine("1. Khách hàng mới lấy số (Enqueue)");
                Console.WriteLine("2. Nhân viên gọi khách tiếp theo (Dequeue)");
                Console.WriteLine("3. Xem danh sách khách đang chờ");
                Console.WriteLine("0. Quay lại menu chính");
                Console.Write("Chọn chức năng: ");
                string chon = Console.ReadLine();

                switch (chon)
                {
                    case "1":
                        Console.Write("Nhập tên khách hàng: ");
                        string ten = Console.ReadLine();
                        Console.Write("Nhập loại dịch vụ (Gửi tiền / Rút tiền / Mở thẻ): ");
                        string dv = Console.ReadLine();

                        KhachHang khMoi = new KhachHang(demSTT++, ten, dv);
                        hangDoiKH.Enqueue(khMoi);
                        Console.WriteLine($"-> Đã xếp hàng: {khMoi}");
                        break;

                    case "2":
                        if (hangDoiKH.Count > 0)
                        {
                            KhachHang khPhucVu = hangDoiKH.Dequeue();
                            Console.WriteLine($"-> Mời khách hàng: {khPhucVu} đến quầy giao dịch!");
                        }
                        else
                        {
                            Console.WriteLine("-> Hiện không có khách hàng nào đang chờ.");
                        }
                        break;

                    case "3":
                        Console.WriteLine($"--- TRẠNG THÁI HÀNG ĐỢI (Đang chờ: {hangDoiKH.Count} khách) ---");
                        if (hangDoiKH.Count == 0) Console.WriteLine("(Trống)");
                        foreach (var kh in hangDoiKH)
                        {
                            Console.WriteLine(kh);
                        }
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
