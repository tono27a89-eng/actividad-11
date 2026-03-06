using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01
{
    internal class Program
    {
        static void Saludar(string nombre   )
        {
            Console.WriteLine("hola, bienvenido: "+nombre);
        }
        static void Main()
        {
            Console.WriteLine("Mostrar un saludo en pantalla utilizando una función Saludar() que imprima “Hola, bienvenido”.");
            Console.WriteLine("Ingrese nombre: ");
            string nombre= Console.ReadLine();
            Saludar(nombre);
        }
    }
}
