using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio2
{
    public class ProductoAlimenticio : Producto
    {
        public DateTime FechaVencimiento { get; set; }

        public ProductoAlimenticio(int id, string nombre, double precioBase, DateTime fechaVencimiento)
            : base(id, nombre, precioBase)
        {
            FechaVencimiento = fechaVencimiento;
        }

        public override double CalcularPrecioFinal()
        {
            int diasRestantes = (FechaVencimiento - DateTime.Now).Days;

            if (diasRestantes <= 0)
                return 0;
            else if (diasRestantes <= 5)
                return PrecioBase * 0.5;
            else
                return PrecioBase;
        }

        public override string ToString()
        {
            return base.ToString() +
                   $" | Alimenticio - Vence: {FechaVencimiento:dd/MM/yyyy}" +
                   $" | Precio final: ${CalcularPrecioFinal():0.00}";
        }
    }
}
