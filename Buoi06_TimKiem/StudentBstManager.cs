using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi06_TimKiem
{
    public class StudentBstManager
    {
        public SvNode Root;

        public void Insert(SinhVien sv)
        {
            Root = InsertRec(Root, sv);
        }

        private SvNode InsertRec(SvNode node, SinhVien sv)
        {
            if (node == null) return new SvNode(sv);

            int cmp = string.Compare(sv.MaSV, node.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0)
                node.Left = InsertRec(node.Left, sv);
            else if (cmp > 0)
                node.Right = InsertRec(node.Right, sv);
            else
                Console.WriteLine($"Mã sinh viên {sv.MaSV} đã tồn tại!");

            return node;
        }

        public SinhVien Search(string maSV)
        {
            SvNode cur = Root;
            while (cur != null)
            {
                int cmp = string.Compare(maSV, cur.Data.MaSV, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return cur.Data;
                cur = (cmp < 0) ? cur.Left : cur.Right;
            }
            return null;
        }

        public void Delete(string maSV)
        {
            Root = DeleteRec(Root, maSV);
        }

        private SvNode DeleteRec(SvNode node, string maSV)
        {
            if (node == null) return null;

            int cmp = string.Compare(maSV, node.Data.MaSV, StringComparison.OrdinalIgnoreCase);
            if (cmp < 0)
            {
                node.Left = DeleteRec(node.Left, maSV);
            }
            else if (cmp > 0)
            {
                node.Right = DeleteRec(node.Right, maSV);
            }
            else
            {
                // Trường hợp 1: Nút lá hoặc chỉ có 1 con
                if (node.Left == null) return node.Right;
                if (node.Right == null) return node.Left;

                // Trường hợp 2: Có đủ 2 con -> thay bằng nút nhỏ nhất cây con phải (inorder successor)
                SvNode minRight = FindMin(node.Right);
                node.Data = minRight.Data;
                node.Right = DeleteRec(node.Right, minRight.Data.MaSV);
            }
            return node;
        }

        private SvNode FindMin(SvNode node)
        {
            while (node.Left != null) node = node.Left;
            return node;
        }

        // Duyệt LNR -> In danh sách theo thứ tự mã sinh viên tăng dần
        public void InTangDanTheoMaSV(SvNode node)
        {
            if (node != null)
            {
                InTangDanTheoMaSV(node.Left);
                Console.WriteLine($"Mã: {node.Data.MaSV,-10} | Tên: {node.Data.Ten,-20} | ĐTB: {node.Data.DiemTB:0.00}");
                InTangDanTheoMaSV(node.Right);
            }
        }
    }
}
