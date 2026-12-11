using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STUDIES
{
    class MyClass
    {
        private static int b;

        public void SetB(int b)
        {
            MyClass.b = b;
        }
        public void PrintB()
        {
            Console.WriteLine(b);
        }
        public void PrintB2()
        {
            Console.WriteLine("Ваши данные: " + b);
        }
    }
    class Program
    {
        static void Main(string[] argg)
        {
            MyClass myClass = new MyClass();
            myClass.SetB(9);

            MyClass myClass2 = new MyClass();
            myClass.PrintB();

            MyClass myClass3 = new MyClass();
            myClass3.PrintB2();
        }
    }
}