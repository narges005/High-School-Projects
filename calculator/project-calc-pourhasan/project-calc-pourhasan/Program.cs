using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_calc_pourhasan
{
    class Program
    {
        static void Main(string[] args)
        {

            int a = 0;
            int b = 0;
            int sum = 1;
            while (sum < 6)
            {
                Console.Clear();
                Console.Write("-------console calculator-------");
                Console.WriteLine();
                Console.WriteLine("\n1. enter A,B=\n2. calc A+B=\n3.  calc A*B=\n4.  calc A/B=\n5.  calc A-B=\n6.   exit=");
                Console.WriteLine("---------------------------------");
                Console.WriteLine("A={0}                  B={1}", a, b);
                Console.WriteLine("---------------------------------");
                Console.WriteLine("Enter Number(1-6):");
                sum = int.Parse(Console.ReadLine());
            switch (sum)
            {
                case 1:
                    Console.Write("enter A=");
                    a = int.Parse(Console.ReadLine());
                    Console.Write("enter B=");
                    b = int.Parse(Console.ReadLine());
                    break;
                case 2:
                    Console.Write(" {0}+{1}={2}",a,b,a+b);
                    Console.ReadKey();
                    break;
                case 3:
                    Console.Write(" {0}*{1}={2}", a, b, a * b);
                    Console.ReadKey();
                    break;
                case 4:
                    Console.Write(" {0}/{1}={2}", a, b, a / b);
                    Console.ReadKey();
                    break;
                case 5:
                    Console.Write(" {0}-{1}={2}", a, b, a - b);
                    Console.ReadKey();
                    break;
                }
            }
            Console.ReadKey();
       }
    }
}
