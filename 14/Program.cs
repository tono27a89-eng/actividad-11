using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _14
{
    internal class Program
    {static double Divi(double num, double num1)
        {
            return num / num1;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Dividir dos números utilizando una función Dividir(double a, double b) que retorne el resultado.");
            Console.WriteLine("ingrese primer valor: ");
            double.TryParse(Console.ReadLine(), out double num);
            Console.WriteLine("ingrese divisor: ");
            double.TryParse(Console.ReadLine(), out Double num1);
            double resul= Divi(num, num1);
            Console.WriteLine("el resultado es: "+resul);
        }

    }
}
