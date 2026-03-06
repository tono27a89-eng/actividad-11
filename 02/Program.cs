using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02
{
    internal class Program
    { static void Nombre(string nombre)
        {
            Console.WriteLine(nombre);
        }
        static void Main()
        {
            Console.WriteLine("Mostrar un nombre en pantalla utilizando una función MostrarNombre().");
            Console.WriteLine("ingrese nombre: ");
            string nombre= Console.ReadLine();
             Nombre(nombre);

        }
    }
}
