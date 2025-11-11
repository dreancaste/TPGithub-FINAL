using System;


namespace TPGithub
{
    class Program
    {
        static void Main()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ GENERAL DE EJERCICIOS ===");
                Console.WriteLine("1. Ejercicio 1 – Gestión de Vehículos");
                Console.WriteLine("2. Ejercicio 2 – Sistema de Empleados");
                Console.WriteLine("3. Ejercicio 3 – Inventario de Productos");
                Console.WriteLine("4. Ejercicio 4 – Sistema Educativo");
                Console.WriteLine("5. Ejercicio 5 – Sistema Bancario");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción inválida.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Ejercicio1.Ejercicio1.Correr1();
                        break;
                    case 2:
                        Ejercicio2.Ejercicio2.Correr2();
                        break;
                    case 3:
                        Ejercicio3.Ejercicio3.Correr3();
                        break;
                    case 4:
                        Ejercicio4.Ejercicio4.Correr4();
                        break;
                    case 5:
                        Ejercicio5.Ejercicio5.Correr5();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }
    }
}
