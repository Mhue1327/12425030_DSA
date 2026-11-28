using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapThucHanh
{
    class Bai5_KiemTraNgoac
    {
        static bool KiemTraChuoiNgoac(string s)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in s)
            {
                if (c == '(')
                {
                    stack.Push(c);
                }
                else if (c == ')')
                {
                    if (stack.Count == 0)
                    {
                        return false;
                    }
                    stack.Pop();
                }
                else
                {
                    return false;
                }
            }

            return stack.Count == 0;
        }

        public static void Chay()
        {
            Console.Write("Nhập chuỗi chỉ chứa ký tự '(' và ')': ");
            string s = Console.ReadLine() ?? "";

            if (KiemTraChuoiNgoac(s))
                Console.WriteLine("Xâu đúng");
            else
                Console.WriteLine("Xâu sai");
        }
    }
}
