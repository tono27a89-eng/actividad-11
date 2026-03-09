using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class Program
    {static
        static void Main(string[] args)
        {
            Console.WriteLine("Determinar el menor de tres números utilizando una función MenorDeTres(int a, int b, int c) que retorne el valor menor.");
            Console.WriteLine("ingrese 1er valor");
            int.TryParse(Console.ReadLine(), out int num);
            Console.WriteLine("ingrese 2do valor");
            int.TryParse(Console.ReadLine(), out int num1);
            Console.WriteLine("ingrese 3er valor");
            int.TryParse(Console.ReadLine(), out int num2);
            int resul= Menor(num1,num,num2);
            Console.WriteLine("el menor es: "+resul);
        }
    }
}
