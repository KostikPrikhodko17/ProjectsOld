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
            int[,,] myArray = new int[3, 2, 3]
            {
                {
                    {1, 2, 3},
                    {3, 2, 1}
                },
                {
                    {5, 7, 10},
                    {4, 8, 12}
                },
                {
                    {5, 5, 5},
                    {7, 7, 7}
                }
            };

            for (int i = 0; i < myArray.GetLength(0); i++)
            {
                for (int j = 0; j < myArray.GetLength(1); j++)
                {
                    for (int k = 0; k < myArray.GetLength(2); k++)
                    {
                        Console.Write(myArray[i,j,k] + " ");
                    }
                }
            }
        }
    }
}