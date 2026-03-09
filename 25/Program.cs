using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25
{
    internal class Program
    {
        static bool Primo(int num)
        {
            if (num < 1)
            {
                Console.WriteLine("ingrese un valor mayor que 1");
                return false;
            }
            else if (num % 2 == 0 || num % 3 == 0 || num % 5 == 0 || num % 7 == 0)
            {
                return true;
            }
            else if (num % num == 0 && num % 1 == 0&&num %2!=00&& num % 3 !=0&& num%5!=0&& num%7 != 0 )
            {
                return true;
            }
            else
            {
                return false;
            }
            
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Determinar si un número es primo utilizando una función EsPrimo(int n) que retorne verdadero o falso.");
            Console.WriteLine("ingrese un numero mayor que 1 para verificar si es primo: ");
            int.TryParse(Console.ReadLine(), out int num);
            bool primo= Primo(num);
            if (primo)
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
