using System;
using System.Collections.Generic;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    static class MyExtensions
    {// использовать метод расширкния лучше в другом namespace
        public static void Print(this DateTime dateTime)
        {
            Console.WriteLine(dateTime);
        }
        public static bool IsDayOfWeek(this DateTime dateTime, DayOfWeek dayOfWeek)
        {
            return dateTime.DayOfWeek == dayOfWeek;
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            //Extension
            DateTime currentDateTime = DateTime.Now;
            currentDateTime.Print();
            Console.WriteLine(currentDateTime.IsDayOfWeek(DayOfWeek.Friday));
        }
    }
}