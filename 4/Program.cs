using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    internal class Program
    {
        static void Linea(string valor)
        {
            Console.WriteLine(valor);
        }
        static void Main()
        {
            Console.WriteLine("Imprimir una línea separadora utilizando una función Linea() que muestre “----------------”." +
                "");
            Linea("  ----------  ");
        }
    }
}
