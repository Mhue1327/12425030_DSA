using System;
using System.Collections.Generic;
using System.Text;

namespace BaiTapUngDung
{
    class StackFrame
    {
        public string TenHam { get; set; }
        public string ThamSo { get; set; }
        public string DiaChiTraVe { get; set; }

        public StackFrame(string tenHam, string thamSo, string diaChiTraVe)
        {
            TenHam = tenHam;
            ThamSo = thamSo;
            DiaChiTraVe = diaChiTraVe;
        }

        public override string ToString()
        {
            return $"{TenHam}({ThamSo}) [Return: {DiaChiTraVe}]";
        }
    }

    class Bai3_CallStack
    {
        static void GoiHam(Stack<StackFrame> callStack, string tenHam, string thamSo, string diaChiTraVe)
        {
            StackFrame frame = new StackFrame(tenHam, thamSo, diaChiTraVe);
            callStack.Push(frame);
            Console.WriteLine($"--> Gọi hàm: {frame}");
            InCallStack(callStack);
        }

        static void TraVeTuHam(Stack<StackFrame> callStack)
        {
            if (callStack.Count > 0)
            {
                StackFrame frame = callStack.Pop();
                Console.WriteLine($"<-- Kết thúc hàm: {frame.TenHam}, trả về {frame.DiaChiTraVe}");
                InCallStack(callStack);
            }
        }

        static void InCallStack(Stack<StackFrame> callStack)
        {
            Console.WriteLine("   Trạng thái Call Stack hiện tại (Từ đỉnh xuống đáy):");
            if (callStack.Count == 0) Console.WriteLine("   (Rỗng)");
            foreach (var f in callStack)
            {
                Console.WriteLine($"   | {f}");
            }
            Console.WriteLine();
        }

        public static void Chay()
        {
            Stack<StackFrame> callStack = new Stack<StackFrame>();

            GoiHam(callStack, "Main", "args", "OS_Exit");
            GoiHam(callStack, "TinhTong", "a=5, b=10", "Main:Line12");
            GoiHam(callStack, "KiemTraSoDuong", "x=5", "TinhTong:Line4");

            TraVeTuHam(callStack);
            TraVeTuHam(callStack);
            TraVeTuHam(callStack);
        }
    }
}
