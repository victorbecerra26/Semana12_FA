using Actividad_Sema_12;
using System;

namespace Actividad12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LIBRERIA miLibreria = new LIBRERIA();
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("        BIENVENIDO A LA LIBRERÍA     ");
                Console.WriteLine("====================================");
                Console.WriteLine("1 - Registrar un nuevo libro");
                Console.WriteLine("2 - Mostrar todos los libros");
                Console.WriteLine("3 - Modificar un libro");
                Console.WriteLine("4 - Eliminar un libro");
                Console.WriteLine("5 - Salir del sistema");
                Console.WriteLine("====================================");
                Console.Write("Seleccione una opción: ");

                string entrada = Console.ReadLine();

                // Validar entrada numérica
                if (!int.TryParse(entrada, out opcion))
                {
                    Console.WriteLine("\nError: debe ingresar un número del 1 al 5.");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Clear();
                        miLibreria.Registrar();
                        break;

                    case 2:
                        Console.Clear();
                        miLibreria.Mostrar();
                        break;

                    case 3:
                        Console.Clear();
                        miLibreria.Modificar();
                        break;

                    case 4:
                        Console.Clear();
                        miLibreria.Eliminar();
                        break;

                    case 5:
                        Console.WriteLine("\nGracias por usar la librería. ¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida. Ingrese un número del 1 al 5.");
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 5);
        }
    }
}

