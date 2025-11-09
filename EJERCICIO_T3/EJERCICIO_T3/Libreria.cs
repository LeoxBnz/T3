using System;
using System.Dynamic;


namespace EJERCICIO_T3
{
    public class Libreria
    {
        string[] nombres = new string[0];
        double[] precios = new double[0];

        public void Registrar()
        {
            Console.Write("\n**** REGISTRO DE LIBROS ****");
            Console.Write("\nIngrese el nombre del libro: ");
            string nom = Console.ReadLine();
            if (nom == null || nom == "")
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nom.ToLower())
                {
                    Console.WriteLine("El libro ya existe en el registro.");
                    return;
                }
            }
            Console.Write("Ingrese el precio del libro: ");
            string entradaPrecio = Console.ReadLine();
            double precio;

            if (!double.TryParse(entradaPrecio, out precio))
            {
                Console.WriteLine("El precio debe ser numérico.");
                return;
            }
            if (precio < 0)
            {
                Console.WriteLine("El precio no puede ser negativo.");
                return;
            }
            if (precio > 1000)
            {
                Console.WriteLine("El precio no puede superar 1000.");
                return;
            }

            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            nombres[nombres.Length - 1] = nom;
            precios[precios.Length - 1] = precio;

            Console.WriteLine("Libro registrado correctamente.");
           
        }
        public void Mostrar()
        {
            Console.WriteLine();
            Console.WriteLine("**** LISTA DE LIBROS REGISTRADOS ****\n");

            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }

            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"Libro {i + 1}:");
                Console.WriteLine($"  Nombre: {nombres[i]}");
                Console.WriteLine($"  Precio: S/ {precios[i]}");
                Console.WriteLine();
            }
           
        }
        public void Modificar()
        {
            Console.WriteLine("**** MODIFICAR LIBRO ****\n");

            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados para modificar.");
                return;
            }

            Console.Write("Ingrese el nombre del libro que desea modificar: ");
            string buscar = Console.ReadLine();

            if (buscar == null || buscar == "")
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            int pos = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == buscar.ToLower())
                {
                    pos = i;
                    break;
                }
            }
            if (pos == -1)
            {
                Console.WriteLine("El libro no existe en el registro.");
                return;
            }

            Console.WriteLine($"\nLibro encontrado: {nombres[pos]} (Precio actual: S/ {precios[pos]})");
            Console.Write("\nIngrese el nuevo nombre del libro: ");
            string nuevoNom = Console.ReadLine();

            if (nuevoNom == null || nuevoNom == "")
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            for (int i = 0; i < nombres.Length; i++)
            {
                if (i != pos && nombres[i].ToLower() == nuevoNom.ToLower())
                {
                    Console.WriteLine("Ya existe un libro con ese nombre.");
                    return;
                }
            }

            Console.Write("Ingrese el nuevo precio del libro: ");
            string entrada = Console.ReadLine();
            double nuevoPrecio;

            if (!double.TryParse(entrada, out nuevoPrecio))
            {
                Console.WriteLine("❌ El precio debe ser numérico.");
                return;
            }
            if (nuevoPrecio < 0)
            {
                Console.WriteLine("❌ El precio no puede ser negativo.");
                return;
            }
            if (nuevoPrecio > 1000)
            {
                Console.WriteLine("❌ El precio no puede superar 1000.");
                return;
            }

            nombres[pos] = nuevoNom;
            precios[pos] = nuevoPrecio;

            Console.WriteLine("\nLibro modificado correctamente.");
        }
        public void Eliminar()
        {
            Console.WriteLine("**** ELIMINAR LIBRO ****");

            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }

            Console.Write("Ingrese el nombre del libro a eliminar: ");
            string nom = Console.ReadLine();

            if (nom == null || nom == "")
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                return;
            }

            int indice = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nom.ToLower())
                {
                    indice = i;
                    break;
                }
            }

            if (indice == -1)
            {
                Console.WriteLine("El libro no se encontró en el registro.");
                return;
            }

            for (int i = indice; i < nombres.Length - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }

            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);

            Console.WriteLine("Libro eliminado correctamente.");
        }
    }
}