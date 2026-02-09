using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            

            Console.WriteLine("Hány éves vagy? ");

            int.TryParse(Console.ReadLine(), out int ev);
            if (ev>=18)
            {
                Console.WriteLine("Ön nagykorú");
            }
            else
            {
                Console.WriteLine("Te kiskorú vagy");
            }

            Console.ReadKey();
        }
    }
}
