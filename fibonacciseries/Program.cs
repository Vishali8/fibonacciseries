using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fibonacciseries
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = 0, j = 1, k;
            Console.WriteLine("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("fibonacci series: \n"+i+ "\n"+ j);
            k = i + j;
            /* while (k < n)
             {
                 Console.WriteLine(k + "\t");
                 i = j;
                 j = k;
                 k = i + j;
             }*/
            for (; k < n;)
            {
                Console.WriteLine(k);
                i = j;
                j = k;
                k = i + j;
            }
            Console.ReadKey();
        }
    }
}
