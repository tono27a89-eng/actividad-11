using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _22
{
    internal class Program
    {static string Texto(string text,int num)
        {
            for (int i = 0; i < num; i++)
            {
                Console.WriteLine(text);
            }
            return text;
            
        }
      
        static void Main(string[] args)
        {
            Console.WriteLine("Repetir un texto varias veces utilizando una función Repetir(string texto, int veces) que retorne el texto repetido.");
            Console.WriteLine("ingrese texto");
            string texto = Console.ReadLine();
            Console.WriteLine("ingrese numero de veces a repetir: ");
            int.TryParse(Console.ReadLine(), out int num);
            string regre= Texto(texto,  num);
            Console.WriteLine("se retorno el texto: "+regre);
        }
    }
}
