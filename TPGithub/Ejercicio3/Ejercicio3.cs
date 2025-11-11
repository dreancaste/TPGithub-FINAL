using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TPGithub.Ejercicio3;

namespace TPGithub.Ejercicio3
{
    public static class Ejercicio3
    {
        static List<Cuenta> cuentas = new List<Cuenta>();

        public static void Correr3()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA BANCARIO ===");
                Console.WriteLine("1. Registrar nueva cuenta");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Extraer");
                Console.WriteLine("4. Actualizar saldos / aplicar intereses");
                Console.WriteLine("5. Listar todas las cuentas");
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
                        RegistrarCuenta();
                        break;
                    case 2:
                        Depositar();
                        break;
                    case 3:
                        Extraer();
                        break;
                    case 4:
                        ActualizarSaldos();
                        break;
                    case 5:
                        ListarCuentas();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del sistema...");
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

        static void RegistrarCuenta()
        {
            Console.Write("Número de cuenta: ");
            int numero = int.Parse(Console.ReadLine());

            Console.Write("Titular: ");
            string titular = Console.ReadLine();

            Console.Write("Saldo inicial: ");
            double saldo = double.Parse(Console.ReadLine());

            Console.Write("Tipo de cuenta (1 = Caja Ahorro / 2 = Cuenta Corriente): ");
            int tipo = int.Parse(Console.ReadLine());

            Cuenta nueva;

            if (tipo == 1)
            {
                Console.Write("Tasa de interés (%): ");
                double tasa = double.Parse(Console.ReadLine());
                nueva = new CajaAhorro(numero, titular, saldo, tasa);
            }
            else
            {
                Console.Write("Límite de descubierto: ");
                double limite = double.Parse(Console.ReadLine());
                nueva = new CuentaCorriente(numero, titular, saldo, limite);
            }

            cuentas.Add(nueva);
            Console.WriteLine("Cuenta registrada correctamente.");
        }

        static void Depositar()
        {
            Console.Write("Número de cuenta: ");
            int numero = int.Parse(Console.ReadLine());

            Cuenta c = cuentas.Find(x => x.NumeroCuenta == numero);
            if (c == null)
            {
                Console.WriteLine("Cuenta no encontrada.");
                return;
            }

            Console.Write("Monto a depositar: ");
            double monto = double.Parse(Console.ReadLine());

            c.Depositar(monto);
            Console.WriteLine($"Depósito realizado. Nuevo saldo: ${c.Saldo:0.00}");
        }

        static void Extraer()
        {
            Console.Write("Número de cuenta: ");
            int numero = int.Parse(Console.ReadLine());

            Cuenta c = cuentas.Find(x => x.NumeroCuenta == numero);
            if (c == null)
            {
                Console.WriteLine("Cuenta no encontrada.");
                return;
            }

            Console.Write("Monto a extraer: ");
            double monto = double.Parse(Console.ReadLine());

            if (c.Extraer(monto))
                Console.WriteLine($"Extracción exitosa. Saldo actual: ${c.Saldo:0.00}");
            else
                Console.WriteLine("Fondos insuficientes o límite excedido.");
        }

        static void ActualizarSaldos()
        {
            foreach (var c in cuentas)
            {
                c.ActualizarSaldo();
            }
            Console.WriteLine("Saldos actualizados correctamente.");
        }

        static void ListarCuentas()
        {
            Console.WriteLine("\n=== LISTADO DE CUENTAS ===");
            if (cuentas.Count == 0)
            {
                Console.WriteLine("No hay cuentas registradas.");
                return;
            }

            Console.WriteLine($"{"N°Cuenta",-10} {"Titular",-20} {"Tipo",-18} {"Saldo",-15} {"Detalle"}");
            Console.WriteLine(new string('-', 80));

            foreach (var c in cuentas)
            {
                string detalle = (c is CajaAhorro ca) ? $"Interés: {ca.TasaInteres}%" :
                                 (c is CuentaCorriente cc) ? $"Descubierto: ${cc.LimiteDescubierto:0.00}" : "";

                Console.WriteLine($"{c.NumeroCuenta,-10} {c.Titular,-20} {c.ObtenerTipo(),-18} ${c.Saldo,-14:0.00} {detalle}");
            }
        }
    }
}

