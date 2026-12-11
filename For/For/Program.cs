using System;

namespace STUDY
{
    class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("цшкл 1 итерация №: " + i);

                for (int j = 1; j <= 4; j++)
                {
                    Console.WriteLine("\tцикл 2 итерация №: " + j);

                    for (int k = 1; k <= 2; k++)
                    {
                        Console.WriteLine("\t\tцикл 3 итерация №: " + k);
                    }
                }
                System.Threading.Thread.Sleep(2000);
            }
        }
    }   
}