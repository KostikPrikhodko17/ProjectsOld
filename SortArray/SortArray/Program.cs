using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDY

{
    class Program
    {
        static void Main(string[] args)
        {
            int[] myArray = { 111, 10, 4, 99, 49, 64, 77, 4, 42, 5 };

            int[] result3 = myArray.Distinct().ToArray(); // OrderBy = сортировка по возрастанию. OrderByDescending = сортировка по убыванию

            Console.WriteLine(result3);

            int result = myArray.Max();

            int result2 = myArray.Min();

            Array.Sort(myArray);

            int result4 = Array.Find(myArray, i => i < 70); // FindLast, FindALL, FindIndex

            Array.Reverse(myArray);

            Console.WriteLine(result4);

            Console.WriteLine("\nБольшше число в массиве: " + result);
            Console.WriteLine("\nМеньшее число в массиве: " + result2);
            Console.WriteLine($"\nСумма всех чисел в массиве: {myArray.Sum()}");
            Console.WriteLine($"\nСумма всех четных чисел в массиве: {myArray.Where(i => i % 2 == 0).Sum()}");
            Console.WriteLine($"\nМеньшее нечетное число в массиве: {myArray.Where(i => i % 2 != 0).Min()}");
        }
    }
}