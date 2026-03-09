using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16
{
    internal class Program
    {static bool Positivo(int num)
        {
            return num > 0;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Determinar si un número es positivo utilizando una función EsPositivo(int n) que retorne verdadero o falso.");
            Console.WriteLine("ingrese un numero: ");
            int.TryParse(Console.ReadLine(), out int num);
            bool posi= Positivo(num);
            Console.WriteLine("es "+posi);
            if (posi)
            {
                Console.WriteLine("verdadero");
            }
            else
            {
                Console.WriteLine("falso");
            }
        }
    }
}
