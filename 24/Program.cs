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
            int mult=1;
            int suma = 0;
            for (int i = num; i >=0 ; i--)
            {
                far = i;
                mult *= far * i;
                
            }
            return mult;
        }
       
        static void Main(string[] args)
        {
            Console.WriteLine("Calcular el factorial de un número utilizando una función Factorial(int n).");
            Console.WriteLine("ingrese numero a encontrar: ");
            int.TryParse(Console.ReadLine(), out int num);
            int factorial  = Factorial(num);
            Console.WriteLine("el factorial es: "+factorial);


        }
    }
}
