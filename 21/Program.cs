using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21
{
    internal class Program
    {static void Vocales(string texto)
        {
            string vocales = "a,e,i,o,u";
            int contador=0;
            foreach (char i in texto)
            {
                if (vocales.Contains(i))
                {
                    contador++;
                }
                
            }
            Console.WriteLine("cantidad de vocales es: "+contador);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Contar la cantidad de vocales dentro de un texto utilizando una función ContarVocales(string texto).");
            Console.WriteLine("ingrese texto");
            string texto = Console.ReadLine();
            Vocales(texto);
        }
    }
}
