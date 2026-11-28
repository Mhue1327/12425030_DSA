using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapUngDung
{
    internal class Bai4_HeThongInAn
    {
        public static void Chay()
        {
            Queue<string> hangDoiIn = new Queue<string>();

            Console.WriteLine("--- NHẬN YÊU CẦU IN ---");
            ThemYeuCauIn(hangDoiIn, "BaoCao_TaiChinh.pdf");
            ThemYeuCauIn(hangDoiIn, "HopDong_LaoDong.docx");
            ThemYeuCauIn(hangDoiIn, "HinhAnh_SuKien.png");

            Console.WriteLine("\n--- TIẾN HÀNH IN ẤN (FIFO) ---");
            while (hangDoiIn.Count > 0)
            {
                string taiLieu = hangDoiIn.Dequeue();
                Console.WriteLine($"Đang in tài liệu: {taiLieu} (Còn lại trong hàng đợi: {hangDoiIn.Count})");
            }
            Console.WriteLine("Đã in xong tất cả tài liệu!");
        }

        static void ThemYeuCauIn(Queue<string> queue, string tenFile)
        {
            queue.Enqueue(tenFile);
            Console.WriteLine($"Đã thêm '{tenFile}' vào hàng đợi.");
        }
    }
}
