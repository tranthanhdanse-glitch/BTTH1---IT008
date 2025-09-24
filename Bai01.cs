using System;
using System.Collections.Generic;
namespace Bai1
{
    public class Tinhtoan
    {
        static bool Kiemtra(int a)
        {
            if (a < 2) return false;
            //Console.WriteLine("//" + Math.Sqrt(a));
            for (int i = 2; i <= Math.Sqrt(a); i++)
            {
                if (a % i == 0) return false;
            }
            return true;
        }
        public static void Tongle(int[] a, int n)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
                if (a[i] % 2 != 0) sum += a[i];
            Console.WriteLine("Tong so le: " + sum);
        }
        public static void SNT(int[] a, int n)
        {
            int dem = 0;
            for (int i = 0; i < n; i++)
                if (Kiemtra(a[i]))
                {
                    dem += 1;
                    //Console.WriteLine(a[i]);
                }
            Console.WriteLine("So luong so nguyen to trong mang: " + dem);
        }
        public static void sochinhphuong(int[] a, int n)
        {
            int jmin = int.MaxValue;
            for (int i = 0; i < n; i++)
                if (Math.Sqrt(a[i]) == (int)Math.Sqrt(a[i]) && a[i] < jmin)
                    jmin = a[i];
            if (jmin == int.MaxValue) jmin = -1;
            Console.WriteLine("So chinh phuong nho nhat: " + jmin);
        }
    }
    class Bai01
    {
        public static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            int[] a = new int[n];
            string[] tam = Console.ReadLine().Split();
            for (int i = 0; i < n; i++)
            {
                a[i] = int.Parse(tam[i]);
            }
            Tinhtoan.Tongle(a, n);
            Tinhtoan.SNT(a, n);
            Tinhtoan.sochinhphuong(a, n);
        }
    }
}