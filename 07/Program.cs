using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _07
{
    internal class Program
    {
        static void Doble(int num)
        {
            int doble = num * 2;
            Console.WriteLine("el doble es: " + doble);

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Mostrar el doble de un número utilizando una función MostrarDoble(int n).");
            Console.WriteLine("ingrese el numero del cual quiere hallar el doble: ");
            int.TryParse(Console.ReadLine(), out int num);
            Doble(num);
        }
    }
}
