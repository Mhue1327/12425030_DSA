using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapThucHanh
{
    class Bai10_KiemTraTrungTo
    {
        static bool LaToanTu(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/';
        }

        static bool LaNgoacMo(char c)
        {
            return c == '(' || c == '[' || c == '{';
        }

        static bool LaNgoacDong(char c)
        {
            return c == ')' || c == ']' || c == '}';
        }

        static bool NgoacKhop(char mo, char dong)
        {
            return (mo == '(' && dong == ')') ||
                   (mo == '[' && dong == ']') ||
                   (mo == '{' && dong == '}');
        }

        public static bool KiemTraHopLe(string bieuThuc)
        {
            if (string.IsNullOrWhiteSpace(bieuThuc)) return false;

            // Loại bỏ khoảng trắng để dễ kiểm tra vị trí liền kề
            string s = bieuThuc.Replace(" ", "");
            if (s.Length == 0) return false;

            // Không bắt đầu hoặc kết thúc bằng toán tử
            if (LaToanTu(s[0]) || LaToanTu(s[s.Length - 1]))
                return false;

            Stack<char> stack = new Stack<char>();

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];

                if (LaNgoacMo(c))
                {
                    stack.Push(c);
                    // Ngay sau ngoặc mở không được là toán tử hoặc ngoặc đóng rỗng ()
                    if (i + 1 < s.Length && (LaToanTu(s[i + 1]) || LaNgoacDong(s[i + 1])))
                        return false;
                }
                else if (LaNgoacDong(c))
                {
                    if (stack.Count == 0) return false;
                    char dinh = stack.Pop();
                    if (!NgoacKhop(dinh, c)) return false;
                }
                else if (LaToanTu(c))
                {
                    // Không có 2 toán tử liên tiếp và trước ngoặc đóng không được là toán tử
                    if (i + 1 < s.Length && (LaToanTu(s[i + 1]) || LaNgoacDong(s[i + 1])))
                        return false;
                }
                else if (!char.IsLetterOrDigit(c) && c != '.')
                {
                    // Ký tự lạ không thuộc toán hạng, toán tử hoặc dấu ngoặc
                    return false;
                }
            }

            // Sau khi duyệt xong, stack phải rỗng
            return stack.Count == 0;
        }

        public static void Chay()
        {
            Console.Write("Nhập biểu thức toán học trung tố: ");
            string bieuThuc = Console.ReadLine() ?? "";

            if (KiemTraHopLe(bieuThuc))
                Console.WriteLine("Biểu thức hợp lệ");
            else
                Console.WriteLine("Biểu thức không hợp lệ");
        }
    }
}
