using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDY
{
            
    // int a = 0;
    // a++; // унарная операция. - производит операцию над одним операндом(a)
    // int a = 0;
    // int b = 1; 

    // int c = a + b; // биннарный оператор. производит операцию над двумя ооперандами(a + b)
    class Program
    {
        static void Main(string[] args)
        {
            bool accesALLowed;

            string storedPassword = "qwerty";
            string enteredPassword = Console.ReadLine();

            accesALLowed = enteredPassword == storedPassword ? true : false;

            Console.WriteLine(accesALLowed);
        }
    }   
}