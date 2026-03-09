using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _09
{
    internal class Program
    {
        static int Suma(int num1, int num2 )
        {
            return num1+ num2;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Sumar dos números utilizando una función SumarMostrar(int a, int b) y mostrar el resultado.");
            Console.WriteLine("ingrese primer valor: ");
            int.TryParse(Console.ReadLine(), out int num1);
            Console.WriteLine("ingrese segundo valor: ");
            int.TryParse(Console.ReadLine() , out int num2);
            int suma= Suma(num1 , num2);
            Console.WriteLine("la suma es: "+suma);
        }
    }
}
