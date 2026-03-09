using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13
{
    internal class Program
    {
        static int Multiplicacion(int n, int n1)
        {
            return n * n1;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Multiplicar dos números utilizando una función Multiplicar(int a, int b) que retorne el resultado.");
            Console.WriteLine("ingrese 1er valor: ");
            int.TryParse(Console.ReadLine(), out int num1);
            Console.WriteLine("ingrese 2do valor: ");
            int.TryParse(Console.ReadLine(),out int num2);
            int resul = Multiplicacion(num1, num2);
            Console.WriteLine("el resultado es: "+resul);
        }

    }
}
