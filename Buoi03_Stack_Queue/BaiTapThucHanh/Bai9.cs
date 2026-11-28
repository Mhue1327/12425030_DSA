using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapThucHanh
{
    class Bai9_TinhHauTo
    {
        static double TinhGiaTriHauTo(string bieuThuc)
        {
            Stack<double> stack = new Stack<double>();
            string[] tokens = bieuThuc.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (double.TryParse(token, out double so))
                {
                    stack.Push(so);
                }
                else if (token == "+" || token == "-" || token == "*" || token == "/")
                {
                    if (stack.Count < 2)
                        throw new InvalidOperationException("Biểu thức hậu tố không hợp lệ!");

                    // Lấy 2 phần tử trên cùng: phần tử pop đầu tiên là a, phần tử pop tiếp theo là b
                    double a = stack.Pop();
                    double b = stack.Pop();
                    double ketQua = 0;

                    switch (token)
                    {
                        case "+":
                            ketQua = b + a;
                            break;
                        case "-":
                            ketQua = b - a;
                            break;
                        case "*":
                            ketQua = b * a;
                            break;
                        case "/":
                            if (a == 0)
                                throw new DivideByZeroException("Lỗi chia cho 0!");
                            ketQua = b / a;
                            break;
                    }

                    stack.Push(ketQua);
                }
                else
                {
                    throw new ArgumentException($"Ký hiệu không hợp lệ: {token}");
                }
            }

            if (stack.Count != 1)
                throw new InvalidOperationException("Biểu thức hậu tố không hợp lệ!");

            return stack.Pop();
        }

        public static void Chay()
        {
            Console.WriteLine("Ví dụ biểu thức hậu tố (cách nhau bởi dấu cách): 3 4 2 * +");
            Console.Write("Nhập biểu thức hậu tố: ");
            string input = Console.ReadLine() ?? "";

            try
            {
                double ketQua = TinhGiaTriHauTo(input);
                Console.WriteLine($"Giá trị của biểu thức là: {ketQua}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
            }
        }
    }
}
