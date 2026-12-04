using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi06_TimKiem
{
    public class PhonebookManager
    {
        private List<Contact> danhBa = new List<Contact>();

        public PhonebookManager()
        {
            danhBa.Add(new Contact("An", "0912345678"));
            danhBa.Add(new Contact("Cường", "0987654321"));
            danhBa.Add(new Contact("Bình", "0905112233"));
        }

        public void HienThi()
        {
            Console.WriteLine("\n--- DANH BẠ NGƯỜI DÙNG ---");
            if (danhBa.Count == 0)
            {
                Console.WriteLine("Danh bạ rỗng.");
                return;
            }
            for (int i = 0; i < danhBa.Count; i++)
            {
                Console.WriteLine($"{i + 1}. Tên: {danhBa[i].TenNguoiDung,-18} | SĐT: {danhBa[i].SoDienThoai}");
            }
        }

        public void ThemNguoiDung(string ten, string sdt)
        {
            danhBa.Add(new Contact(ten, sdt));
            Console.WriteLine("Đã thêm người dùng vào danh bạ.");
        }

        public void XoaNguoiDungTheoTen(string ten)
        {
            int idx = danhBa.FindIndex(c => string.Equals(c.TenNguoiDung, ten, StringComparison.CurrentCultureIgnoreCase));
            if (idx >= 0)
            {
                danhBa.RemoveAt(idx);
                Console.WriteLine($"Đã xóa '{ten}' khỏi danh bạ.");
            }
            else
            {
                Console.WriteLine($"Không tìm thấy '{ten}' để xóa.");
            }
        }

        // Tìm kiếm tuần tự theo tên hoặc số điện thoại
        public void TimKiemTuanTu(string tuKhoa)
        {
            bool found = false;
            for (int i = 0; i < danhBa.Count; i++)
            {
                if (danhBa[i].TenNguoiDung.IndexOf(tuKhoa, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    danhBa[i].SoDienThoai.Contains(tuKhoa))
                {
                    Console.WriteLine($"Tìm thấy tại vị trí {i + 1}: {danhBa[i].TenNguoiDung} - {danhBa[i].SoDienThoai}");
                    found = true;
                }
            }
            if (!found) Console.WriteLine("Không tìm thấy kết quả phù hợp.");
        }

        // Sắp xếp theo tên người dùng (Bubble Sort)
        public void SapXepTheoTen()
        {
            int n = danhBa.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (string.Compare(danhBa[j].TenNguoiDung, danhBa[j + 1].TenNguoiDung, StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        Contact tmp = danhBa[j];
                        danhBa[j] = danhBa[j + 1];
                        danhBa[j + 1] = tmp;
                    }
                }
            }
            Console.WriteLine("Đã sắp xếp danh bạ theo tên người dùng.");
        }

        // Tìm kiếm nhị phân theo tên (yêu cầu danh sách đã sắp xếp theo tên)
        public void TimKiemNhiPhanTheoTen(string tenCanTim)
        {
            SapXepTheoTen();
            int left = 0, right = danhBa.Count - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int cmp = string.Compare(danhBa[mid].TenNguoiDung, tenCanTim, StringComparison.CurrentCultureIgnoreCase);
                if (cmp == 0)
                {
                    Console.WriteLine($"Tìm thấy (Binary Search): {danhBa[mid].TenNguoiDung} - SĐT: {danhBa[mid].SoDienThoai}");
                    return;
                }
                if (cmp < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            Console.WriteLine($"Không tìm thấy tên '{tenCanTim}' bằng tìm kiếm nhị phân.");
        }
    }
}
