using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace STUDIES
{
    class Point
    {
        int z = 3;
        public int x = 1;
        private int y = 44;

        private void PrintX()
        {
            Console.WriteLine($"X: {x}");
        }
        public void PrintY()
        {
            Console.WriteLine($"Y: {y}");
        }
        public void PrintPoint()
        {
            PrintX();
            PrintY();
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            Point point = new Point();

            // point.PrintY();
            point.PrintPoint();

            var typeInfo = typeof(Point).
                GetFields(BindingFlags.Instance | 
                          BindingFlags.NonPublic | 
                          BindingFlags.Public);

            foreach (var item in typeInfo)
            {
                Console.WriteLine($"{item.Name}\t IsPrivate: {item.IsPrivate}\t IsPublic: {item.IsPublic}");
            }
        }
    }
}