using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03
{
    internal class Program
    {
        static void Mensaje(string mensaje )
        {
            Console.WriteLine(mensaje);
        }
        static void Main()
        {
            Console.WriteLine("Mostrar un mensaje en pantalla utilizando una función MostrarMensaje() que imprima “Programación en C#");
            Mensaje("Programación en C#");
        }
    }
}
