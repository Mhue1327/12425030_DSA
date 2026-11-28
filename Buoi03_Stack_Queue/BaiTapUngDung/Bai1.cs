using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapUngDung
{
    internal class Bai1_KiemTraBieuThuc
    {
        static bool KiemTraHopLe(string bieuThuc)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in bieuThuc)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0) return false;

                    char dinh = stack.Pop();
                    if (!LaCapNgoacKhop(dinh, c))
                    {
                        return false;
                    }
                }
            }

            return stack.Count == 0;
        }

        static bool LaCapNgoacKhop(char mo, char dong)
        {
            return (mo == '(' && dong == ')') ||
                   (mo == '[' && dong == ']') ||
                   (mo == '{' && dong == '}');
        }

        public static void Chay()
        {
            Console.Write("Nhập biểu thức cần kiểm tra (hoặc Enter để dùng mẫu): ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                string bt1 = "{[a + b] * (c - d)}";
                string bt2 = "((a + b] * c)";
                Console.WriteLine($"Biểu thức '{bt1}': {(KiemTraHopLe(bt1) ? "Hợp lệ" : "Không hợp lệ")}");
                Console.WriteLine($"Biểu thức '{bt2}': {(KiemTraHopLe(bt2) ? "Hợp lệ" : "Không hợp lệ")}");
            }
            else
            {
                Console.WriteLine($"Biểu thức '{input}': {(KiemTraHopLe(input) ? "Hợp lệ" : "Không hợp lệ")}");
            }
        }
    }
}
