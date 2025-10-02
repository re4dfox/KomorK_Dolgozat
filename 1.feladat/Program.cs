using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("egy kg alma ara:");

            int egykg = int.Parse(Console.ReadLine());

            Console.WriteLine("hany kg almat veszel:");
            int hanykilo = int.Parse(Console.ReadLine());

            int addossze = egykg * hanykilo;

            Console.WriteLine($"ennyi alma ara{addossze} korona");

            Console.ReadKey();
        }
    }
}
