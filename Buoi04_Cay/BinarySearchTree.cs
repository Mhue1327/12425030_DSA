using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi04_Cay
{
    public class BinarySearchTree
    {
        public Node Root;

        public BinarySearchTree()
        {
            Root = null;
        }

        // Hàm thêm một giá trị vào cây nhị phân tìm kiếm (BST)
        public void Insert(int value)
        {
            Root = InsertRec(Root, value);
        }

        private Node InsertRec(Node T, int value)
        {
            if (T == null)
            {
                return new Node(value);
            }
            if (value < T.info)
            {
                T.left = InsertRec(T.left, value);
            }
            else if (value > T.info)
            {
                T.right = InsertRec(T.right, value);
            }
            return T;
        }

        // Tìm kiếm một nút có giá trị X (dùng hỗ trợ cho bài đếm số con của 1 nút)
        public Node Search(Node T, int x)
        {
            if (T == null || T.info == x)
                return T;
            if (x < T.info)
                return Search(T.left, x);
            return Search(T.right, x);
        }

        // =========================================================================
        // BÀI 3 (4.3) & BÀI 1 (6.7.2): Đếm tổng số nút trên cây nhị phân
        // =========================================================================
        public int Count(Node T)
        {
            if (T == null)
                return 0;
            return Count(T.left) + Count(T.right) + 1;
        }

        // =========================================================================
        // BÀI 4 (4.3) & BÀI 3, 8 (6.7.2): Duyệt cây theo thứ tự NLR, LNR, LRN
        // =========================================================================
        // Duyệt tiền tự: Node - Left - Right (NLR)
        public void PreOrder(Node T)
        {
            if (T != null)
            {
                Console.Write(T.info + " ");
                PreOrder(T.left);
                PreOrder(T.right);
            }
        }

        // Duyệt trung tự: Left - Node - Right (LNR) -> Xuất tăng dần với BST
        public void InOrder(Node T)
        {
            if (T != null)
            {
                InOrder(T.left);
                Console.Write(T.info + " ");
                InOrder(T.right);
            }
        }

        // Duyệt hậu tự: Left - Right - Node (LRN)
        public void PostOrder(Node T)
        {
            if (T != null)
            {
                PostOrder(T.left);
                PostOrder(T.right);
                Console.Write(T.info + " ");
            }
        }

        // =========================================================================
        // BÀI 5 (4.3) & BÀI 2 (6.7.2): Tính tổng giá trị các nút trên cây
        // =========================================================================
        public long Sum(Node T)
        {
            if (T == null)
                return 0;
            return T.info + Sum(T.left) + Sum(T.right);
        }

        // =========================================================================
        // BÀI 6 (4.3) & BÀI 4 (6.7.2): In ra các nút có giá trị chẵn (duyệt NLR)
        // =========================================================================
        public void PrintEven(Node T)
        {
            if (T != null)
            {
                if (T.info % 2 == 0)
                    Console.Write(T.info + " ");
                PrintEven(T.left);
                PrintEven(T.right);
            }
        }

        // =========================================================================
        // BÀI 7 (4.3) & BÀI 5 (6.7.2): Đếm số nút có giá trị chẵn
        // =========================================================================
        public int CountEven(Node T)
        {
            if (T == null)
                return 0;
            return ((T.info % 2 == 0) ? 1 : 0) + CountEven(T.left) + CountEven(T.right);
        }

        // =========================================================================
        // BÀI 8 (4.3) & BÀI 7 (6.7.2): Hiển thị các giá trị nằm trên cây con trái của gốc
        // =========================================================================
        public void PrintLeftSubtree(Node T)
        {
            if (T == null || T.left == null)
            {
                Console.Write("Cây rỗng hoặc không có cây con trái.");
                return;
            }
            InOrder(T.left);
        }

        // =========================================================================
        // BÀI 6 (6.7.2): Đếm số con trực tiếp của một nút trên cây nhị phân
        // =========================================================================
        public int CountChildren(Node target)
        {
            if (target == null)
                return -1; // Nút không tồn tại

            int count = 0;
            if (target.left != null) count++;
            if (target.right != null) count++;
            return count;
        }
    }
}