using System;

namespace STUDY
{
    class Program
    {
        static void Main(string[] args)
        {
            uint oddNumbersCount = 0; // нечетные числа
            uint evenNumbersCount = 0; // четные числа

            Console.WriteLine("Введите первое число диапазона: ");
            int currentValue = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите последнее число диапазона: ");
            int limit = int.Parse(Console.ReadLine());

            while (currentValue <= limit)
            {
                if (currentValue % 2 == 0)
                {
                    evenNumbersCount++;
                }
                else
                {
                    oddNumbersCount++;
                }
                currentValue++;
            }

            Console.WriteLine("Количество нечетных чисед: " + oddNumbersCount);
            Console.WriteLine("Количество четных чисел: " + evenNumbersCount);
            Console.ReadKey();
        }
    }   
}