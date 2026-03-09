using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15
{
    internal class Program
    {static bool Espar(int num)
        {
            return num % 2 == 0;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Determinar si un número es par utilizando una función EsPar(int n) que retorne verdadero o falso.");
            Console.WriteLine("ingrese Numero: ");
            int.TryParse(Console.ReadLine(), out int num);
            bool espar = Espar(num);
            Console.WriteLine("es: "+espar);
        }
    }
}
