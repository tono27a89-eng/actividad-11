using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _14
{
    internal class Program
    {static int Divi(int num, int num1)
        {
            return num / num1;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Dividir dos números utilizando una función Dividir(double a, double b) que retorne el resultado.");
            Console.WriteLine("ingrese primer valor: ");
            int.TryParse(Console.ReadLine(), out int num);
            Console.WriteLine("ingrese divisor: ");
            int.TryParse(Console.ReadLine(), out int num1);
            double resul= Divi(num, num1);
            Console.WriteLine("el resultado es: "+resul);
        }

    }
}
