using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace _12
{
    internal class Program
    {
        static int Resta(int num1, int num2)
        { return num1 - num2; }
        static void Main(string[] args)
        {
            Console.WriteLine("Restar dos números utilizando una función Restar(int a, int b) que retorne el resultado.");
            Console.WriteLine("ingrese valor 1: ");
            int.TryParse(Console.ReadLine(), out int num1);
            Console.WriteLine("ingrese valor 2: ");
            int.TryParse(Console.ReadLine(), out int num2);
            int resta = Resta(num1, num2);
            Console.WriteLine("la resta es: "+resta);
        }
    }
}
