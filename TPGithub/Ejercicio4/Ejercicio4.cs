using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio4
{
    public static class Ejercicio4
    {
        static List<Empleado> empleados = new List<Empleado>();

        public static void Correr4()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== Sistema de Empleados ===");
                Console.WriteLine("1. Agregar empleado");
                Console.WriteLine("2. Modificar empleado");
                Console.WriteLine("3. Eliminar empleado");
                Console.WriteLine("4. Listar empleados");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        AgregarEmpleado();
                        break;
                    case 2:
                        ModificarEmpleado();
                        break;
                    case 3:
                        EliminarEmpleado();
                        break;
                    case 4:
                        ListarEmpleados();
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        static void AgregarEmpleado()
        {
            Console.Write("Ingrese ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            Console.Write("Sueldo base: ");
            double sueldoBase = double.Parse(Console.ReadLine());

            Console.Write("Tipo (1 = Permanente / 2 = Temporal): ");
            int tipo = int.Parse(Console.ReadLine());

            Empleado nuevoEmpleado;

            if (tipo == 1)
            {
                Console.Write("Años de antigüedad: ");
                int antiguedad = int.Parse(Console.ReadLine());
                nuevoEmpleado = new EmpleadoPermanente(id, nombre, apellido, sueldoBase, antiguedad);
            }
            else
            {
                Console.Write("Horas trabajadas: ");
                int horas = int.Parse(Console.ReadLine());
                Console.Write("Valor por hora: ");
                double valorHora = double.Parse(Console.ReadLine());
                nuevoEmpleado = new EmpleadoTemporal(id, nombre, apellido, sueldoBase, horas, valorHora);
            }

            empleados.Add(nuevoEmpleado);
            Console.WriteLine("Empleado agregado correctamente.");
        }

        static void ModificarEmpleado()
        {
            Console.Write("Ingrese el ID del empleado a modificar: ");
            int id = int.Parse(Console.ReadLine());

            Empleado emp = empleados.Find(e => e.Id == id);

            if (emp == null)
            {
                Console.WriteLine("Empleado no encontrado.");
                return;
            }

            Console.WriteLine($"Modificando a: {emp.Nombre} {emp.Apellido}");

            Console.Write("Nuevo nombre (dejar vacío para mantener): ");
            string nuevoNombre = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoNombre)) emp.Nombre = nuevoNombre;

            Console.Write("Nuevo apellido (dejar vacío para mantener): ");
            string nuevoApellido = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoApellido)) emp.Apellido = nuevoApellido;

            Console.Write("Nuevo sueldo base (dejar vacío para mantener): ");
            string nuevoSueldo = Console.ReadLine();
            if (!string.IsNullOrEmpty(nuevoSueldo)) emp.SueldoBase = double.Parse(nuevoSueldo);

            if (emp is EmpleadoPermanente)
            {
                Console.Write("Nueva antigüedad (dejar vacío para mantener): ");
                string nuevaAnt = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevaAnt))
                    ((EmpleadoPermanente)emp).AniosAntiguedad = int.Parse(nuevaAnt);
            }
            else if (emp is EmpleadoTemporal)
            {
                Console.Write("Nuevas horas trabajadas (dejar vacío para mantener): ");
                string nuevasHoras = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevasHoras))
                    ((EmpleadoTemporal)emp).HorasTrabajadas = int.Parse(nuevasHoras);

                Console.Write("Nuevo valor por hora (dejar vacío para mantener): ");
                string nuevoValor = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevoValor))
                    ((EmpleadoTemporal)emp).ValorHora = double.Parse(nuevoValor);
            }

            Console.WriteLine("Empleado modificado correctamente.");
        }

        static void EliminarEmpleado()
        {
            Console.Write("Ingrese el ID del empleado a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            Empleado emp = empleados.Find(e => e.Id == id);

            if (emp == null)
            {
                Console.WriteLine("Empleado no encontrado.");
                return;
            }

            empleados.Remove(emp);
            Console.WriteLine("Empleado eliminado correctamente.");
        }

        static void ListarEmpleados()
        {
            Console.WriteLine("\n=== Lista de empleados ===");
            if (empleados.Count == 0)
            {
                Console.WriteLine("No hay empleados registrados.");
            }
            else
            {
                foreach (var emp in empleados)
                {
                    Console.WriteLine(emp.ToString());
                }
            }
        }
    }
}
