using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05
{
    internal class Program
    {
        static void Menu()
        {
            Console.WriteLine("menu");
            Console.WriteLine(" 1. ingresar");
            Console.WriteLine("2. modificar");
            Console.WriteLine("3. ver");
            Console.WriteLine("0. salir");
           
           
        }
       
        static void Main()
        {
            Console.WriteLine("Mostrar un menú simple utilizando una función MostrarMenu() con tres opciones.");
            Menu();
            
            int.TryParse(Console.ReadLine(), out int opcion);
        }
    }
}
