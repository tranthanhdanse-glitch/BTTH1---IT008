using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai06
{
    class Tinhtoan
    {
        static bool Kiemtra(int a)
        {
            if (a < 2) return false;
            // Console.WriteLine("//" + Math.Sqrt(a));
            for (int i = 2; i <= Math.Sqrt(a); i++)
            {
                if (a % i == 0) return false;
            }
            return true;
        }
        public static void Xuatmatran(int[,] a, int n, int m)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write(a[i, j] + " ");
                Console.WriteLine();
            }
        }
        public static void MinMaxmatran(int[,] a, int n, int m)
        {
            int jmin = 1000000;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    if (a[i, j] < jmin) jmin = a[i, j];
            }
            int jmax = a[0, 0];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    if (a[i, j] > jmax) jmax = a[i, j];
            }
            Console.WriteLine("Phan tu nho nhat ma tran: " + jmin);
            Console.WriteLine("Phan tu lon nhat ma tran: " + jmax);
        }
        public static void Maxdong(int[,] a, int n, int m)
        {
            int jmax = int.MinValue;
            int key = -1;
            for (int i = 0; i < n; i++)
            {
                int tong = 0;
                for (int j = 0; j < m; j++)
                    tong += a[i, j];
                if (tong > jmax)
                {
                    jmax = tong;
                    key = i;
                }    
            }
            Console.WriteLine("Dong co tong lon nhat ma tran: " + key);
        }
        public static void TongkoNT(int[,] a, int n, int m)
        {
            int tong = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    if (!Kiemtra(a[i, j])) tong += a[i, j];
            }
            Console.WriteLine("Tong cac so khong nguyen to: " + tong);
        }
        public static void Xoadong(ref int[,] a, ref int n, ref int m, int k)
        {
            int[,] tam = new int[n - 1, m];
            int newrow = 0;
            for (int i = 0; i < n; i++)
            {
                if (i == k) continue;
                for (int j = 0; j < m; j++)
                    tam[newrow, j] = a[i, j];
                ++newrow;
            }
            n -= 1;
            a = tam;
        }
        public static void Xoacot(ref int[,] a, ref int n, ref int m)
        {
            int jmax = a[0, 0];
            int key = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    if (a[i, j] > jmax)
                    {
                        jmax = a[i, j];
                        key = j;
                    }
            }
            int[,] tam = new int[n, m - 1];
            int newcol = 0;
            for (int j = 0; j < m; j++)
            {
                if (j == key) continue;
                for (int i = 0; i < n; i++)
                    tam[i, newcol] = a[i, j];
                ++newcol;
            }
            m -= 1;
            a = tam;
        }
    }
    class Program
    {
        public static void Main()
        {
            Console.Write("Nhap hang: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Nhap cot: ");
            int m = int.Parse(Console.ReadLine());
            int[,] a = new int[n, m];
            for (int i = 0; i < n; i++)
            {
                string[] row = Console.ReadLine().Split();
                for (int j = 0; j < m; j++)
                    a[i, j] = int.Parse(row[j]);
            }
            Tinhtoan.Xuatmatran(a, n, m);
            Tinhtoan.MinMaxmatran(a, n, m);
            Tinhtoan.Maxdong(a, n, m);
            Tinhtoan.TongkoNT(a, n, m);
            Console.Write("Chon dong muon xoa: ");
            int k = int.Parse(Console.ReadLine());
            Tinhtoan.Xoadong(ref a, ref n, ref m, k);
            Console.WriteLine("Ma tran sau khi xoa dong " + k + ": ");
            Tinhtoan.Xuatmatran(a, n, m);
            Tinhtoan.Xoacot(ref a, ref n, ref m);
            Console.WriteLine("Ma tran sau khi xoa cot: ");
            Tinhtoan.Xuatmatran(a, n, m);
        }
    }
}
