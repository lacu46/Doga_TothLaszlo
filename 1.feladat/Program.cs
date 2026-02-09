using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            


            Console.WriteLine("mennyibe kerül egy kilogramm alma: ");
            int.TryParse(Console.ReadLine(), out int ar);
            Console.WriteLine("hány kilogramm almát szeretnél venni? ");
            int.TryParse(Console.ReadLine(), out int vesz);

            Console.WriteLine($"Ennyi az alma ára: {ar*vesz} korona ");
            

            Console.ReadKey();



        }
    }
}
