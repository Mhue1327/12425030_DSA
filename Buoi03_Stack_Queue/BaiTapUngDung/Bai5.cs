using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapUngDung
{
    class DataPacket
    {
        public int Id { get; set; }
        public string NoiDung { get; set; }

        public DataPacket(int id, string noiDung)
        {
            Id = id;
            NoiDung = noiDung;
        }
    }

    class Bai5_DuongTruyenDuLieu
    {
        public static void Chay()
        {
            Queue<DataPacket> mangTruyen = new Queue<DataPacket>();
            Random rand = new Random();

            for (int i = 1; i <= 5; i++)
            {
                mangTruyen.Enqueue(new DataPacket(i, $"Dữ liệu khối #{i}"));
                Console.WriteLine($"[Gửi] Đã đưa Gói tin #{i} vào đường truyền.");
            }

            Console.WriteLine("\n--- BỘ ĐỊNH TUYẾN XỬ LÝ GÓI TIN ---");
            while (mangTruyen.Count > 0)
            {
                DataPacket packet = mangTruyen.Dequeue();
                int doTre = rand.Next(300, 800);
                Thread.Sleep(doTre);

                if (rand.Next(1, 101) <= 20)
                {
                    Console.WriteLine($"[Lỗi] Gói tin #{packet.Id} bị hỏng do nhiễu mạng (Trễ: {doTre}ms) -> Yêu cầu gửi lại!");
                }
                else
                {
                    Console.WriteLine($"[Nhận thành công] Gói tin #{packet.Id}: '{packet.NoiDung}' (Độ trễ: {doTre}ms)");
                }
            }
        }
    }
}
