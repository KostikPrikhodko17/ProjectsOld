using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class Program
    {
        static void Main(string[] argg)
        {
            int[,] myArray = new int[2, 3]
            {
                {1, 5, 10},
                {17, 32, 89}
            };
            for (int i = 0; i < myArray.GetLength(0); i++)
            {
                Console.WriteLine("Page: " +  (i + 1));
                for (int j = 0; j < myArray.GetLength(1); j++)
                {
                    Console.Write(myArray[i,j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}