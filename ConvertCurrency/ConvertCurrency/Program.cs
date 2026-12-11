using System;

namespace STUDY
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Конвертор долларов в рубли. ");

            double priceOneDollar = 89.08;

            Console.Write("Введите сумму долларов, которую надо перевести в рубли: ");

            Double convert = Convert.ToDouble(Console.ReadLine());

            double result = convert * priceOneDollar;

            Console.WriteLine(result);
        }
    }
}