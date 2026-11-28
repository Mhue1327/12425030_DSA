using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapUngDung
{
    class TrinhDuyetWeb
    {
        private Stack<string> backStack = new Stack<string>();
        private Stack<string> forwardStack = new Stack<string>();
        private string trangHienTai = "Trang chủ (Home)";

        public void TruyCapTrang(string url)
        {
            backStack.Push(trangHienTai);
            trangHienTai = url;
            forwardStack.Clear();
            HienThiTrangThai($"Truy cập: {url}");
        }

        public void Back()
        {
            if (backStack.Count == 0)
            {
                Console.WriteLine("[!] Không thể quay lại (Back stack trống).");
                return;
            }
            forwardStack.Push(trangHienTai);
            trangHienTai = backStack.Pop();
            HienThiTrangThai("Nhấn Back");
        }

        public void Forward()
        {
            if (forwardStack.Count == 0)
            {
                Console.WriteLine("[!] Không thể chuyển tiếp (Forward stack trống).");
                return;
            }
            backStack.Push(trangHienTai);
            trangHienTai = forwardStack.Pop();
            HienThiTrangThai("Nhấn Forward");
        }

        private void HienThiTrangThai(string hanhDong)
        {
            Console.WriteLine($"{hanhDong} -> Đang ở: [{trangHienTai}]");
        }
    }

    class Bai2_TrinhDuyetWeb
    {
        public static void Chay()
        {
            TrinhDuyetWeb browser = new TrinhDuyetWeb();

            browser.TruyCapTrang("google.com");
            browser.TruyCapTrang("github.com");
            browser.TruyCapTrang("stackoverflow.com");

            browser.Back();
            browser.Back();
            browser.Forward();
            browser.TruyCapTrang("microsoft.com");
            browser.Forward();
        }
    }
}
