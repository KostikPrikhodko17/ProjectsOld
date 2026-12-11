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
            int[] myArray = {1, 2, 3};

            Console.WriteLine("\nВывод массива: ");

            for (int i = myArray.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(myArray[i]);
            }
        }
    }
}