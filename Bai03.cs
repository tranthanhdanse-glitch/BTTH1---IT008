using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Bai03
{
    class Thucthi
    {
        public static string Kiemtra(int ngay, int thang, int nam)
        {
            if (thang == 1 || thang == 3 || thang == 5 || thang == 7 || thang == 8 || thang == 10 || thang == 12)
            {
                if (ngay > 0 && ngay <= 31) return "Hop le"; return "Khong hop le";
            }
            else
            if (thang == 2)
            {
                if ((nam % 4 == 0 && nam % 100 != 0) || (nam % 400 == 0))
                {
                    if (ngay > 0 && ngay <= 29) return "Hop le"; return "Khong hop le";
                }
                else
                {
                    if (ngay > 0 && ngay <= 28) return "Hop le"; return "Khong hop le";
                }
            }
            else
            {
                if (ngay > 0 && ngay <= 30) return "Hop le"; return "Khong hop le";
            }

        }
    }
    class Program
    {
        public static void Main()
        {
            int ngay = int.Parse(Console.ReadLine());
            int thang = int.Parse(Console.ReadLine());
            int nam = int.Parse(Console.ReadLine());
            Console.WriteLine("Ket qua: " + Thucthi.Kiemtra(ngay, thang, nam));
        }

    }
}
