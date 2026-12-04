using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi05_SapXep
{
    public class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public double Diem1 { get; set; }
        public double Diem2 { get; set; }
        public double Diem3 { get; set; }

        public double DiemTrungBinh
        {
            get { return (Diem1 + Diem2 + Diem3) / 3.0; }
        }

        public SinhVien(string maSV, string hoTen, double d1, double d2, double d3)
        {
            MaSV = maSV;
            HoTen = hoTen;
            Diem1 = d1;
            Diem2 = d2;
            Diem3 = d3;
        }

        public void HienThi()
        {
            Console.WriteLine($"{MaSV,-10} | {HoTen,-22} | {Diem1,5:0.0} | {Diem2,5:0.0} | {Diem3,5:0.0} | ĐTB: {DiemTrungBinh,5:0.00}");
        }
    }
}