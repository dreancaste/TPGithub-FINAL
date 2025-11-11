using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio1
{
    public static class Ejercicio1
    {
        static List<Vehiculo> listaVehiculos = new List<Vehiculo>();
        public static void Correr1()
        {

            int opcion;
            do
            {
                Console.WriteLine("\n===== GESTIÓN DE VEHÍCULOS =====");
                Console.WriteLine("1. Agregar vehículo");
                Console.WriteLine("2. Modificar vehículo");
                Console.WriteLine("3. Eliminar vehículo");
                Console.WriteLine("4. Mostrar todos");
                Console.WriteLine("0. Salir");
                Console.Write("Ingrese una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        AgregarVehiculo();
                        break;
                    case 2:
                        ModificarVehiculo();
                        break;
                    case 3:
                        EliminarVehiculo();
                        break;
                    case 4:
                        MostrarVehiculos();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 0);
        }


        static void AgregarVehiculo()
        {
            Console.WriteLine("\n--- Agregar Vehículo ---");
            Console.Write("Ingrese tipo (1=Auto, 2=Moto, 3=Camión): ");
            int tipo = int.Parse(Console.ReadLine());

            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Marca: ");
            string marca = Console.ReadLine();
            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();
            Console.Write("Año: ");
            int anio = int.Parse(Console.ReadLine());

            switch (tipo)
            {
                case 1:
                    Console.Write("Cantidad de puertas: ");
                    int puertas = int.Parse(Console.ReadLine());
                    listaVehiculos.Add(new Auto(id, marca, modelo, anio, puertas));
                    break;
                case 2:
                    Console.Write("Cilindrada (cc): ");
                    int cilindrada = int.Parse(Console.ReadLine());
                    listaVehiculos.Add(new Moto(id, marca, modelo, anio, cilindrada));
                    break;
                case 3:
                    Console.Write("Capacidad de carga (kg): ");
                    double carga = double.Parse(Console.ReadLine());
                    listaVehiculos.Add(new Camion(id, marca, modelo, anio, carga));
                    break;
                default:
                    Console.WriteLine("Tipo inválido.");
                    break;
            }

            Console.WriteLine("Vehículo agregado correctamente.");
        }

        static void MostrarVehiculos()
        {
            Console.WriteLine("\n--- Lista de Vehículos ---");
            if (listaVehiculos.Count == 0)
                Console.WriteLine("No hay vehículos cargados.");
            else
                foreach (Vehiculo v in listaVehiculos)
                    v.MostrarDatos();
        }

        static void ModificarVehiculo()
        {
            Console.Write("\nIngrese el ID del vehículo a modificar: ");
            int id = int.Parse(Console.ReadLine());

            Vehiculo encontrado = null;

            foreach (Vehiculo v in listaVehiculos)
            {

                PropertyInfo propId = v.GetType().GetProperty("Id", BindingFlags.NonPublic | BindingFlags.Instance);
                int valorId = (int)propId.GetValue(v);

                if (valorId == id)
                {
                    encontrado = v;
                    break;
                }
            }

            if (encontrado == null)
            {
                Console.WriteLine("Vehículo no encontrado.");
                return;
            }

            Console.Write("Nueva marca: ");
            string nuevaMarca = Console.ReadLine();
            Console.Write("Nuevo modelo: ");
            string nuevoModelo = Console.ReadLine();
            Console.Write("Nuevo año: ");
            int nuevoAnio = int.Parse(Console.ReadLine());

            Type tipo = encontrado.GetType();
            tipo.GetProperty("Marca", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(encontrado, nuevaMarca);
            tipo.GetProperty("Modelo", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(encontrado, nuevoModelo);
            tipo.GetProperty("Anio", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(encontrado, nuevoAnio);

            Console.WriteLine("✅ Vehículo modificado correctamente.");
        }

        static void EliminarVehiculo()
        {
            Console.Write("\nIngrese el ID del vehículo a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            Vehiculo encontrado = null;

            foreach (Vehiculo v in listaVehiculos)
            {
                PropertyInfo propId = v.GetType().GetProperty("Id", BindingFlags.NonPublic | BindingFlags.Instance);
                int valorId = (int)propId.GetValue(v);

                if (valorId == id)
                {
                    encontrado = v;
                    break;
                }
            }

            if (encontrado == null)
            {
                Console.WriteLine("Vehículo no encontrado.");
            }
            else
            {
                listaVehiculos.Remove(encontrado);
                Console.WriteLine("✅ Vehículo eliminado correctamente.");
            }
        }
    }
}

