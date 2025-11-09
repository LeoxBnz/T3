using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_T3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti;
            Libreria b = new Libreria();

            do
            {
                Console.Clear();
                Console.WriteLine("BIENVENIDOS AL SISTEMA DE REGISTRO DE LIBROS\n");
                Console.WriteLine("**** Menu de opciones ****");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Modificar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("0. Salir");

                int opc;

                while (true)
                {
                    Console.Write("Ingrese una opcion: ");
                    if (int.TryParse(Console.ReadLine(), out opc) && opc >= 0 && opc <= 4)
                        break;
                    else Console.WriteLine("Ingrese una opcion valida\n");
                }

                switch (opc)
                {
                    case 0: return;
                    case 1: b.Registrar(); break;
                    case 2: b.Mostrar(); break;
                    case 3: b.Modificar(); break;
                    case 4: b.Eliminar(); break;
                }

                while (true)
                {
                    Console.Write("¿Desea continuar (S/N): ");
                    conti = Console.ReadLine();
                    if (conti == "s" || conti == "n") break;
                    else Console.WriteLine("Ingrese unicamente 's' o 'n'\n");
                }
            } while (conti == "s");
        }
    }
}
