using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi06_TimKiem
{
    public static class ArrayAndStudentSortSearch
    {
        // =====================================================================
        // BÀI 3 (5.3): Sắp xếp mảng số nguyên tăng dần (Bubble Sort)
        // =====================================================================
        public static void BubbleSortTangDan(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int tmp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = tmp;
                    }
                }
            }
        }

        // =====================================================================
        // BÀI 5 (5.3): Tìm kiếm tuyến tính và tìm kiếm nhị phân trên mảng int
        // =====================================================================
        public static int LinearSearch(int[] arr, int x)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == x) return i;
            }
            return -1;
        }

        public static int BinarySearch(int[] arrSorted, int x)
        {
            int left = 0, right = arrSorted.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (arrSorted[mid] == x) return mid;
                if (arrSorted[mid] < x) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }

        // =====================================================================
        // BÀI 4 & BÀI 6 (5.3): Quản lý, sắp xếp, lọc và xây dựng BST sinh viên
        // =====================================================================
        public static void InDanhSachSV(List<SinhVien> ds, string title)
        {
            Console.WriteLine($"\n--- {title} ---");
            foreach (var sv in ds)
            {
                sv.InThongTin();
            }
        }

        public static void SapXepSVTheoTen(List<SinhVien> ds)
        {
            for (int i = 0; i < ds.Count - 1; i++)
                for (int j = 0; j < ds.Count - i - 1; j++)
                    if (string.Compare(ds[j].Ten, ds[j + 1].Ten, StringComparison.CurrentCultureIgnoreCase) > 0)
                        (ds[j], ds[j + 1]) = (ds[j + 1], ds[j]);
        }

        public static void SapXepSVTheoMaTangDan(List<SinhVien> ds)
        {
            for (int i = 0; i < ds.Count - 1; i++)
                for (int j = 0; j < ds.Count - i - 1; j++)
                    if (string.Compare(ds[j].MaSV, ds[j + 1].MaSV, StringComparison.OrdinalIgnoreCase) > 0)
                        (ds[j], ds[j + 1]) = (ds[j + 1], ds[j]);
        }

        public static void SapXepSVTheoDiemGiamDan(List<SinhVien> ds)
        {
            for (int i = 0; i < ds.Count - 1; i++)
                for (int j = 0; j < ds.Count - i - 1; j++)
                    if (ds[j].DiemTB < ds[j + 1].DiemTB)
                        (ds[j], ds[j + 1]) = (ds[j + 1], ds[j]);
        }

        public static void InSinhVienDiemTren7(List<SinhVien> ds)
        {
            Console.WriteLine("\n--- SINH VIÊN CÓ ĐIỂM TB > 7 ---");
            bool any = false;
            foreach (var sv in ds)
            {
                if (sv.DiemTB > 7.0)
                {
                    sv.InThongTin();
                    any = true;
                }
            }
            if (!any) Console.WriteLine("Không có sinh viên nào có Điểm TB > 7.");
        }

        public static StudentBstManager BuildBstFromList(List<SinhVien> ds)
        {
            StudentBstManager bst = new StudentBstManager();
            foreach (var sv in ds)
            {
                bst.Insert(sv);
            }
            return bst;
        }
    }
}
