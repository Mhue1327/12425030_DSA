using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapThucHanh
{
    class Bai11_TinhTrungTo
    {
        // Kiểm tra s có phải toán hạng (số) hay không
        static bool IsOperand(string s)
        {
            return float.TryParse(s, out _);
        }

        // Độ ưu tiên của toán tử
        static int Pri(string op)
        {
            if (op == "*" || op == "/") return 2;
            if (op == "+" || op == "-") return 1;
            return 0;
        }

        // Chuẩn hóa chuỗi nhập vào để tách token bằng dấu cách kể cả khi người dùng viết dính nhau (vd: "3+(2*4)")
        static string ChuanHoaChuoi(string input)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in input)
            {
                if (c == '+' || c == '-' || c == '*' || c == '/' || c == '(' || c == ')')
                {
                    sb.Append($" {c} ");
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        // Kiểm tra biểu thức chỉ gồm 0-9, +, -, *, /, (, ) và hợp lệ về cấu trúc
        static bool KiemTraHopLe(string expr)
        {
            if (string.IsNullOrWhiteSpace(expr)) return false;

            foreach (char c in expr)
            {
                if (!char.IsDigit(c) && c != '.' && c != ' ' &&
                    c != '+' && c != '-' && c != '*' && c != '/' &&
                    c != '(' && c != ')')
                {
                    return false;
                }
            }

            string s = expr.Replace(" ", "");
            if (s.Length == 0) return false;

            string ops = "+-*/";
            if (ops.Contains(s[0]) || ops.Contains(s[s.Length - 1]))
                return false;

            Stack<char> st = new Stack<char>();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '(')
                {
                    st.Push(c);
                    if (i + 1 < s.Length && (ops.Contains(s[i + 1]) || s[i + 1] == ')'))
                        return false;
                }
                else if (c == ')')
                {
                    if (st.Count == 0) return false;
                    st.Pop();
                    // Sau ')' không được nối thẳng số hoặc '(' (vd: "(2+3)4")
                    if (i + 1 < s.Length && (char.IsDigit(s[i + 1]) || s[i + 1] == '('))
                        return false;
                }
                else if (ops.Contains(c))
                {
                    if (i + 1 < s.Length && (ops.Contains(s[i + 1]) || s[i + 1] == ')'))
                        return false;
                }
                else if (char.IsDigit(c))
                {
                    // Trước '(' không được là số dính liền (vd: "3(2+4)")
                    if (i + 1 < s.Length && s[i + 1] == '(')
                        return false;
                }
            }

            return st.Count == 0;
        }

        // Chuyển biểu thức trung tố E sang hậu tố E1
        static string HauTo(string E)
        {
            Stack<string> St = new Stack<string>();
            StringBuilder E1 = new StringBuilder();

            string chuanHoa = ChuanHoaChuoi(E);
            IEnumerable<string> enumer = chuanHoa.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string s in enumer)
            {
                if (s == "(")
                {
                    St.Push(s);
                }
                else if (s == ")")
                {
                    while (St.Count > 0 && St.Peek() != "(")
                    {
                        E1.Append(St.Pop() + " ");
                    }
                    // Loại bỏ '(' ra khỏi Stack
                    if (St.Count > 0) St.Pop();
                }
                else if (IsOperand(s))
                {
                    E1.Append(s + " ");
                }
                else // s là toán tử +, -, *, /
                {
                    while (St.Count > 0 && Pri(St.Peek()) >= Pri(s))
                    {
                        E1.Append(St.Pop() + " ");
                    }
                    St.Push(s);
                }
            }

            // Lấy nốt các toán tử còn lại trong Stack
            while (St.Count > 0)
            {
                E1.Append(St.Pop() + " ");
            }

            return E1.ToString().Trim();
        }

        // Tính giá trị biểu thức hậu tố
        static float TinhGiaTriHauTo(string postfix)
        {
            Stack<float> stack = new Stack<float>();
            IEnumerable<string> enumer = postfix.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string x in enumer)
            {
                if (IsOperand(x))
                {
                    stack.Push(float.Parse(x));
                }
                else
                {
                    float x2 = stack.Pop();
                    float x1 = stack.Pop();
                    float r = 0;

                    switch (x)
                    {
                        case "+": r = x1 + x2; break;
                        case "-": r = x1 - x2; break;
                        case "*": r = x1 * x2; break;
                        case "/":
                            if (x2 == 0) throw new DivideByZeroException("Lỗi: Không thể chia cho 0!");
                            r = x1 / x2;
                            break;
                    }
                    stack.Push(r);
                }
            }

            return stack.Pop();
        }

        public static void Chay()
        {
            Console.Write("Nhập biểu thức trung tố (ví dụ: 3 + (2 * 4)): ");
            string trungTo = Console.ReadLine() ?? "";

            if (!KiemTraHopLe(trungTo))
            {
                Console.WriteLine("Lỗi: Biểu thức trung tố không hợp lệ!");
                return;
            }

            try
            {
                string hauTo = HauTo(trungTo);
                float ketQua = TinhGiaTriHauTo(hauTo);

                Console.WriteLine($"Biểu thức hậu tố tương ứng: {hauTo}");
                Console.WriteLine($"Giá trị của biểu thức: {ketQua}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
