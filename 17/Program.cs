using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17
{
    internal class Program
    {static int Mayor(int num, int num1)
        {
           if (num > num1)
            {
                return num;
            }
            else
            {
                return num1;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Determinar el mayor de dos números utilizando una función Mayor(int a, int b) que retorne el valor mayor.");
            Console.WriteLine("ingrese 1er valor");
            int.TryParse(Console.ReadLine(), out int num);
            Console.WriteLine("ingrese 2do valor: ");
            int.TryParse(Console.ReadLine(),out int num1);
            int resul= Mayor(num1,num);
            Console.WriteLine("el mayor es: "+resul);
        }
    }
}
