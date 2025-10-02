using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // k= 2*r*pi
            //t=r(2)*pi


            Console.WriteLine();

            double d = int.Parse(Console.ReadLine());

            double r = 2 * d;

           double kerulet = 2 * r *Math.PI;

            double terulet = r*r*Math.PI;

            Console.WriteLine($"a kor kerulete:{kerulet}\na kor terulete:{terulet}");


            Console.ReadKey();
        }
    }
}
