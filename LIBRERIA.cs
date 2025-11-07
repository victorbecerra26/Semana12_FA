using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_Sema_12
{
    internal class LIBRERIA
    {
        string[] titulos = new string[0];
        double[] costos = new double[0];
        int contador = 0;

        public void Registrar()
        {
            string titulo;
            double costo;

            while (true)
            {
                Console.Write("\nIngrese el nombre del libro: ");
                titulo = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(titulo))
                {
                    Console.WriteLine("\nError: El nombre no puede estar vacío o solo con espacios.");
                    continue;
                }

                bool duplicado = false;
                for (int i = 0; i < titulos.Length; i++)
                {
                    if ((titulos[i] != null) && (titulo == titulos[i]))
                    {
                        duplicado = true;
                        break;
                    }
                }

                if (duplicado)
                {
                    Console.WriteLine("\nError: Este libro ya está registrado.");
                    continue;
                }

                Console.Write("\nIngrese el precio del libro: ");
                if (double.TryParse(Console.ReadLine(), out costo) && (costo >= 0 && costo <= 1000))
                {
                    Console.WriteLine("\nPrecio ingresado correctamente.");
                    break;
                }
                else
                {
                    Console.WriteLine("\nError: Precio inválido. Debe ser un número entre 0 y 1000.");
                }
            }

            Array.Resize(ref titulos, titulos.Length + 1);
            Array.Resize(ref costos, costos.Length + 1);

            titulos[contador] = titulo;
            costos[contador] = costo;
            contador++;

            Console.WriteLine("\nLibro registrado. Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        public void Mostrar()
        {
            Console.WriteLine("\nTÍTULO\t\tPRECIO\n");

            for (int i = 0; i < titulos.Length && i < costos.Length; i++)
            {
                Console.WriteLine($"{titulos[i]}\t\t{costos[i]:C2}");
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        public void Modificar()
        {
            int indice = -1;
            Console.Write("\nIngrese el nombre del libro a modificar: ");
            string titulo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(titulo))
            {
                Console.WriteLine("\nError: Nombre inválido.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < titulos.Length; i++)
            {
                if (titulo == titulos[i])
                {
                    indice = i;
                    break;
                }
            }

            if (indice == -1)
            {
                Console.WriteLine("\nEl libro no existe.");
                Console.ReadKey();
                return;
            }

            // Modificar título
            string nuevoTitulo;
            while (true)
            {
                Console.Write("\nIngrese el nuevo nombre del libro: ");
                nuevoTitulo = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nuevoTitulo))
                {
                    Console.WriteLine("\nError: No puede dejar el nombre vacío.");
                    continue;
                }

                bool duplicado = false;
                for (int i = 0; i < titulos.Length; i++)
                {
                    if (i != indice && nuevoTitulo == titulos[i])
                    {
                        duplicado = true;
                        break;
                    }
                }

                if (duplicado)
                {
                    Console.WriteLine("\nError: Nombre ya registrado.");
                    continue;
                }

                titulos[indice] = nuevoTitulo;
                Console.WriteLine("\nTítulo modificado correctamente.");
                break;
            }

            // Modificar precio
            double nuevoCosto;
            while (true)
            {
                Console.Write("\nIngrese el nuevo precio del libro: ");
                if (double.TryParse(Console.ReadLine(), out nuevoCosto) && (nuevoCosto >= 0 && nuevoCosto <= 1000))
                {
                    costos[indice] = nuevoCosto;
                    Console.WriteLine("\nPrecio modificado correctamente.");
                    break;
                }
                else
                {
                    Console.WriteLine("\nError: Precio inválido. Debe ser un número entre 0 y 1000.");
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        public void Eliminar()
        {
            int indice = -1;
            Console.Write("\nIngrese el nombre del libro a eliminar: ");
            string titulo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(titulo))
            {
                Console.WriteLine("\nError: Nombre vacío.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < titulos.Length; i++)
            {
                if (titulo == titulos[i])
                {
                    indice = i;
                    break;
                }
            }

            if (indice == -1)
            {
                Console.WriteLine("\nEl libro no existe.");
                Console.ReadKey();
                return;
            }

            for (int j = indice; j < titulos.Length - 1 && j < costos.Length - 1; j++)
            {
                titulos[j] = titulos[j + 1];
                costos[j] = costos[j + 1];
            }

            Array.Resize(ref titulos, titulos.Length - 1);
            Array.Resize(ref costos, costos.Length - 1);
            contador--;

            Console.WriteLine("\nLibro eliminado correctamente.");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}
