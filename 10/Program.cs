using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10
{
    internal class Program
    {
        static void Imprimir(string texto, int num)
        {
            for (int i = 0; i < num; i++)
            {
                Console.WriteLine(texto);
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Imprimir un texto varias veces utilizando una función ImprimirRepetido(string texto, int veces).");
            Console.WriteLine("ingrese texto: ");
            string texto = Console.ReadLine();
            Console.WriteLine("ingrese numero de veces: ");
            int.TryParse(Console.ReadLine(),out int num);
            Imprimir(texto,num);
        }
    }
}
