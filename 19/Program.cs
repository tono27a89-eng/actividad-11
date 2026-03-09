using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _19
{
    internal class Program
    {static bool Multi(int num, int num1)
        {
           return num% num1 == 0;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Determinar si un número es múltiplo de otro utilizando una función EsMultiplo(int n, int m) que retorne verdadero o falso");
            Console.WriteLine("ingrese numero ");
            int.TryParse(Console.ReadLine(), out int num);
            Console.WriteLine("ingrese segundo numero");
            int.TryParse(Console.ReadLine(), out int num1);
            bool mul = Multi(num,num1);
            if (mul)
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
