using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai05
{
    class Thucthi
    {
        public static bool Kiemtra(int ngay, int thang, int nam)
        {
            if (thang == 1 || thang == 3 || thang == 5 || thang == 7 || thang == 8 || thang == 10 || thang == 12)
            {
                if (ngay > 0 && ngay <= 31) return true; return false;
            }
            else
            if (thang == 2)
            {
                if ((nam % 4 == 0 && nam % 100 != 0) || (nam % 400 == 0))
                {
                    if (ngay > 0 && ngay <= 29) return true; return false;
                }
                else
                {
                    if (ngay > 0 && ngay <= 28) return true; return false;
                }
            }
            else
            {
                if (ngay > 0 && ngay <= 30) return true; return false;
            }

        }
    }
    class Program
    {
        public static void Main()
        {
            Console.Write("Nhap ngay: ");
            int ngay = int.Parse(Console.ReadLine());
            Console.Write("Nhap thang: ");
            int thang = int.Parse(Console.ReadLine());
            Console.Write("Nhap nam: ");
            int nam = int.Parse(Console.ReadLine());
            if (Thucthi.Kiemtra(ngay, thang, nam))
            {
                DateTime date = new DateTime(nam, thang, ngay);
                DayOfWeek dayOfWeek = date.DayOfWeek;
                string thu = "";
                switch (dayOfWeek)
                {
                    case DayOfWeek.Sunday: thu = "Chu nhat"; break;
                    case DayOfWeek.Monday: thu = "Thu hai"; break;
                    case DayOfWeek.Tuesday: thu = "Thu ba"; break;
                    case DayOfWeek.Wednesday: thu = "Thu tu"; break;
                    case DayOfWeek.Thursday: thu = "Thu nam"; break;
                    case DayOfWeek.Friday: thu = "Thu sau"; break;
                    case DayOfWeek.Saturday: thu = "Thu bay"; break;
                }
                Console.WriteLine($"{thu}, Ngay {ngay}, Thang {thang}, Nam {nam}");
            }
            else
            {
                Console.WriteLine("Ngay thang nam khong hop le");
            }
        }
    }
}
