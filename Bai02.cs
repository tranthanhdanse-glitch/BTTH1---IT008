using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Bai2
{
    public class Tinhtoan
    {
        static bool Kiemtra(int a)
        {
            if (a < 2) return false;
            for (int i = 2; i <= Math.Sqrt(a); i++)
            {
                if (a % i == 0) return false;
            }
            return true;
        }
        public static void SNT(int n)
        {
            int tong = 0;
            for (int i = 0; i < n; i++)
            {
                if (Kiemtra(i)) tong += i;
            }
            Console.WriteLine("Tong cac so nguyen to <" + n + ": " + tong);
        }
    }
    class Program
    {
        public static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            Tinhtoan.SNT(n);
        }
    }
}
