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
            int[,] myArray = new int[3, 3] 
            {
                { 1, 2, 4 },
                { 1, 1, 1 },
                {  5, 1, 1}
            };
            Console.WriteLine(myArray[2, 0]);
        }
    }
}