using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace _23
{
    internal class Program
    {static int Suma()
        {
            Console.WriteLine("ingrese la cantidad de numeros que desea sumar: ");
            int.TryParse(Console.ReadLine(), out int num);
            int suma = 0;
            for (int i = 0; i < num; i++)
            {
                Console.WriteLine($"ingrese el numero No.{i+1} es: ");
                int.TryParse(Console.ReadLine(),out int num1);
                suma += num1;
            }
            return suma;
        }
        
        static void Main(string[] args)
        {
            Console.WriteLine("Calcular la suma de los números del 1 hasta N utilizando una función SumarDel1AlN(int n).");
            int suma = Suma();
            Console.WriteLine("la suma es: "+suma);

        }
    }
}
