using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06
{
    internal class Program
    {
        static void Saludar(string nombre)
        {
            Console.WriteLine("Hola "+ nombre);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Saludar a una persona utilizando una función Saludar(string nombre) que imprima “Hola + nombre”");
            Console.WriteLine("ingrese nombre: ");
            string nombre = Console.ReadLine();
            Saludar(nombre);
        }
    }
}
