using System.Text;

namespace Buoi04_Cay
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            BinarySearchTree bst = new BinarySearchTree();

            // Khởi tạo dữ liệu mẫu cho cây
            int[] sampleData = { 50, 30, 70, 20, 40, 60, 80, 15, 25, 35 };
            foreach (int x in sampleData)
            {
                bst.Insert(x);
            }

            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine("==========================================================");
                Console.WriteLine("        CHƯƠNG TRÌNH THỰC HÀNH CÂY NHỊ PHÂN (BST)         ");
                Console.WriteLine("==========================================================");
                Console.Write("Cây hiện tại (duyệt LNR): ");
                bst.InOrder(bst.Root);
                Console.WriteLine("\n----------------------------------------------------------");
                Console.WriteLine("1. Thêm một nút mới vào cây");
                Console.WriteLine("2. [Bài 3 - 4.3 / Bài 1 - 6.7.2] Đếm tổng số nút trên cây");
                Console.WriteLine("3. [Bài 4 - 4.3 / Bài 3,8 - 6.7.2] Duyệt cây (NLR, LNR, LRN)");
                Console.WriteLine("4. [Bài 5 - 4.3 / Bài 2 - 6.7.2] Tính tổng giá trị các nút");
                Console.WriteLine("5. [Bài 6 - 4.3 / Bài 4 - 6.7.2] In các nút có giá trị chẵn");
                Console.WriteLine("6. [Bài 7 - 4.3 / Bài 5 - 6.7.2] Đếm số nút có giá trị chẵn");
                Console.WriteLine("7. [Bài 8 - 4.3 / Bài 7 - 6.7.2] In các nút trên cây con trái");
                Console.WriteLine("8. [Bài 6 - 6.7.2] Đếm số con của một nút bất kỳ");
                Console.WriteLine("0. Thoát");
                Console.WriteLine("==========================================================");
                Console.Write("Nhập lựa chọn của bạn: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    choice = -1;
                }

                Console.WriteLine();
                switch (choice)
                {
                    case 1:
                        Console.Write("Nhập giá trị nguyên cần thêm: ");
                        if (int.TryParse(Console.ReadLine(), out int val))
                        {
                            bst.Insert(val);
                            Console.WriteLine($"Đã thêm {val} vào cây.");
                        }
                        else
                        {
                            Console.WriteLine("Giá trị không hợp lệ!");
                        }
                        break;

                    case 2:
                        Console.WriteLine($"Tổng số nút trên cây là: {bst.Count(bst.Root)}");
                        break;

                    case 3:
                        Console.Write("Duyệt tiền tự (NLR): ");
                        bst.PreOrder(bst.Root);
                        Console.Write("\nDuyệt trung tự (LNR): ");
                        bst.InOrder(bst.Root);
                        Console.Write("\nDuyệt hậu tự (LRN): ");
                        bst.PostOrder(bst.Root);
                        Console.WriteLine();
                        break;

                    case 4:
                        Console.WriteLine($"Tổng giá trị các nút trên cây là: {bst.Sum(bst.Root)}");
                        break;

                    case 5:
                        Console.Write("Các nút có giá trị chẵn (theo NLR): ");
                        bst.PrintEven(bst.Root);
                        Console.WriteLine();
                        break;

                    case 6:
                        Console.WriteLine($"Số lượng nút có giá trị chẵn là: {bst.CountEven(bst.Root)}");
                        break;

                    case 7:
                        Console.Write("Các giá trị trên cây con trái của gốc (theo LNR): ");
                        bst.PrintLeftSubtree(bst.Root);
                        Console.WriteLine();
                        break;

                    case 8:
                        Console.Write("Nhập giá trị của nút cần đếm số con: ");
                        if (int.TryParse(Console.ReadLine(), out int nodeVal))
                        {
                            Node found = bst.Search(bst.Root, nodeVal);
                            if (found == null)
                            {
                                Console.WriteLine($"Không tìm thấy nút có giá trị {nodeVal} trên cây.");
                            }
                            else
                            {
                                Console.WriteLine($"Nút {nodeVal} có {bst.CountChildren(found)} nút con trực tiếp.");
                            }
                        }
                        break;

                    case 0:
                        Console.WriteLine("Kết thúc chương trình.");
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ, vui lòng chọn lại!");
                        break;
                }

                if (choice != 0)
                {
                    Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
                    Console.ReadKey();
                }

            } while (choice != 0);
        }
    }
}
