using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08
{
    internal class Program
    {
        static void Cuadrado(int num)
        {
            int cuadrado= num * num;
            Console.WriteLine("el cuadrado es: "+cuadrado);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Mostrar el cuadrado de un número utilizando una función MostrarCuadrado(int n).");
            Console.WriteLine("Ingrese el numero que desea: ");
            int.TryParse(Console.ReadLine(), out int num);
            Cuadrado(num);
        }
    }
}
