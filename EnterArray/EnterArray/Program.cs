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
            int[] myArray = new int[3];

            Console.WriteLine("Введите 3 числа для массива.");

            myArray[0] = int.Parse(Console.ReadLine());
            myArray[1] = int.Parse(Console.ReadLine());
            myArray[2] = int.Parse(Console.ReadLine());

            for (int i = 0; i < myArray.Length; i++)
            {
                Console.Write($"Ваше число: {myArray[i]}\n\n");
            }
        }
    }
}