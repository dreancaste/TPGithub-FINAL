using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TPGithub.Ejercicio2;

namespace TPGithub.Ejercicio2
{
    public static class Ejercicio2
    {
        static List<Producto> productos = new List<Producto>();

        public static void Correr2()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== Sistema de Inventario ===");
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Modificar producto");
                Console.WriteLine("3. Eliminar producto");
                Console.WriteLine("4. Listar productos");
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
                        AgregarProducto();
                        break;
                    case 2:
                        ModificarProducto();
                        break;
                    case 3:
                        EliminarProducto();
                        break;
                    case 4:
                        ListarProductos();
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

        static void AgregarProducto()
        {
            Console.Write("Ingrese ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Precio base: ");
            double precioBase = double.Parse(Console.ReadLine());

            Console.Write("Tipo (1 = Alimenticio / 2 = Electrónico): ");
            int tipo = int.Parse(Console.ReadLine());

            Producto nuevo;

            if (tipo == 1)
            {
                Console.Write("Fecha de vencimiento (dd/mm/aaaa): ");
                DateTime fecha = DateTime.Parse(Console.ReadLine());
                nuevo = new ProductoAlimenticio(id, nombre, precioBase, fecha);
            }
            else
            {
                Console.Write("Meses de garantía: ");
                int meses = int.Parse(Console.ReadLine());
                nuevo = new ProductoElectronico(id, nombre, precioBase, meses);
            }

            productos.Add(nuevo);
            Console.WriteLine("Producto agregado correctamente.");
        }

        static void ModificarProducto()
        {
            Console.Write("Ingrese el ID del producto a modificar: ");
            int id = int.Parse(Console.ReadLine());

            Producto prod = productos.Find(p => p.Id == id);

            if (prod == null)
            {
                Console.WriteLine("Producto no encontrado.");
                return;
            }

            Console.Write("Nuevo nombre (vacío para mantener): ");
            string nuevoNombre = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoNombre)) prod.Nombre = nuevoNombre;

            Console.Write("Nuevo precio base (vacío para mantener): ");
            string nuevoPrecio = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoPrecio)) prod.PrecioBase = double.Parse(nuevoPrecio);

            if (prod is ProductoAlimenticio)
            {
                Console.Write("Nueva fecha de vencimiento (vacío para mantener): ");
                string nuevaFecha = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevaFecha))
                    ((ProductoAlimenticio)prod).FechaVencimiento = DateTime.Parse(nuevaFecha);
            }
            else if (prod is ProductoElectronico)
            {
                Console.Write("Nuevos meses de garantía (vacío para mantener): ");
                string nuevaGarantia = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevaGarantia))
                    ((ProductoElectronico)prod).MesesGarantia = int.Parse(nuevaGarantia);
            }

            Console.WriteLine("Producto modificado correctamente.");
        }

        static void EliminarProducto()
        {
            Console.Write("Ingrese el ID del producto a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            Producto prod = productos.Find(p => p.Id == id);

            if (prod == null)
            {
                Console.WriteLine("Producto no encontrado.");
                return;
            }

            productos.Remove(prod);
            Console.WriteLine("Producto eliminado correctamente.");
        }

        static void ListarProductos()
        {
            Console.WriteLine("\n=== INVENTARIO COMPLETO ===");

            if (productos.Count == 0)
            {
                Console.WriteLine("No hay productos registrados.");
                return;
            }

            Console.WriteLine($"{"ID",-5} {"Nombre",-20} {"Tipo",-15} {"Precio Base",-15} {"Precio Final",-15} {"Info adicional"}");
            Console.WriteLine(new string('-', 85));

            foreach (var p in productos)
            {
                string tipo = "";
                string infoExtra = "";

                if (p is ProductoAlimenticio pa)
                {
                    tipo = "Alimenticio";
                    infoExtra = $"Vence: {pa.FechaVencimiento:dd/MM/yyyy}";
                }
                else if (p is ProductoElectronico pe)
                {
                    tipo = "Electrónico";
                    infoExtra = $"Garantía: {pe.MesesGarantia} meses";
                }

                Console.WriteLine($"{p.Id,-5} {p.Nombre,-20} {tipo,-15} ${p.PrecioBase,-14:0.00} ${p.CalcularPrecioFinal(),-14:0.00} {infoExtra}");
            }
        }

    }
}
