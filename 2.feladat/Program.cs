using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("Első szám: ");
            int.TryParse(Console.ReadLine(), out int szam1);
            Console.WriteLine("Második szám: ");
            int.TryParse(Console.ReadLine(), out int szam2);

            Console.WriteLine($"A szám hányadosa: {szam1/szam2}");



            Console.ReadKey();


        }
    }
}
