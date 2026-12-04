using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi06_TimKiem
{
    public class Contact
    {
        public string TenNguoiDung { get; set; }
        public string SoDienThoai { get; set; }

        public Contact(string ten, string sdt)
        {
            TenNguoiDung = ten;
            SoDienThoai = sdt;
        }
    }

    // Dùng cho Bài 2 (8.9.2) và Bài 4, 6 (5.3): Sinh viên
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string Ten { get; set; }
        public string NgaySinh { get; set; }
        public string QueQuan { get; set; }
        public string Lop { get; set; }
        public double DiemTB { get; set; }

        public SinhVien(string maSV, string ten, double diemTB, string ngaySinh = "", string queQuan = "", string lop = "")
        {
            MaSV = maSV;
            Ten = ten;
            DiemTB = diemTB;
            NgaySinh = ngaySinh;
            QueQuan = queQuan;
            Lop = lop;
        }

        public void InThongTin()
        {
            Console.WriteLine($"{MaSV,-10} | {Ten,-20} | {Lop,-10} | {NgaySinh,-12} | {QueQuan,-15} | ĐTB: {DiemTB,4:0.00}");
        }
    }

    // Nút cây nhị phân tìm kiếm quản lý SinhVien theo MaSV
    public class SvNode
    {
        public SinhVien Data;
        public SvNode Left;
        public SvNode Right;

        public SvNode(SinhVien sv)
        {
            Data = sv;
            Left = null;
            Right = null;
        }
    }
}
