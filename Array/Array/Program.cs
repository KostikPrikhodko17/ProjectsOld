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
            int[] myArray = new int[] { 57, 56, 27, 26, 24, 22, 20, 17 };

            int yearsOld = myArray[0];

            Console.WriteLine($"Возраст папы: {yearsOld} лет.\t\t\t Возрраст мамы {myArray[1]} лет.");
            Console.WriteLine($"\t\tРазница в годах: {yearsOld - myArray[1]} год.");
            Console.WriteLine($"Возраст Рувима: {myArray[2]}");
            Console.WriteLine($"\t\tРазница в годах: {yearsOld - myArray[2]} год.");
            Console.WriteLine($"Возрвст Андрея: {myArray[3]}");
            Console.WriteLine($"\t\tРазница в годах: {yearsOld - myArray[3]} год.");
            Console.WriteLine($"Возраст Яны: {myArray[4]}");
            Console.WriteLine($"\t\tРазница в годах: {yearsOld - myArray[4]} год.");
            Console.WriteLine($"Возраст Павлика: {myArray[5]}");
            Console.WriteLine($"\t\tРазница в годах: {yearsOld - myArray[5]} год.");
            Console.WriteLine($"Возраст Аллы: {myArray[6]}");
            Console.WriteLine($"\t\tРазница в годах: {yearsOld - myArray[6]} год.");
            Console.WriteLine($"Возраст Константина: {myArray[7]}");
            Console.WriteLine($"\t\tРазница в годах: {yearsOld - myArray[7]} год.");
        }
    }
}