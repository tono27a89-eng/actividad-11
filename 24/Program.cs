using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24
{
    internal class Program
    {static int Factorial(int num)
            
        {
            int far;
            int mult=0;
            
            for (int i = num; i >=0 ; i--)
            {
                far = num * i;
                mult += far;

            }
            return mult;
        }
       
        static void Main(string[] args)
        {
            Console.WriteLine("Calcular el factorial de un número utilizando una función Factorial(int n).");
            Console.WriteLine("ingrese numero a encontrar: ");
            int.TryParse(Console.ReadLine(), out int num);
            if (num > 0)
            {
                int factorial = Factorial(num);
                Console.WriteLine("el factorial es: " + factorial);
            }
            else
            {
                Console.WriteLine("ingrese numero positivo");
            }


        }
    }
}
