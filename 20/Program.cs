using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20
{
    internal class Program
    {
        static void Contar(string texto)
        {
           int num= texto.Length;
            Console.WriteLine("los caracteres son: "+num);

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Contar la cantidad de caracteres de un texto utilizando una función ContarLetras(string texto).");
            Console.WriteLine("ingrese texto:");
            string texto = Console.ReadLine();
            Contar(texto);

        }
    }
}
