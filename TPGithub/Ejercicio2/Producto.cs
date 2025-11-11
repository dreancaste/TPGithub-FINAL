using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio2
{
    public abstract class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double PrecioBase { get; set; }

        public Producto(int id, string nombre, double precioBase)
        {
            Id = id;
            Nombre = nombre;
            PrecioBase = precioBase;
        }

        public abstract double CalcularPrecioFinal();

        public override string ToString()
        {
            return $"{Id} - {Nombre} | Precio base: ${PrecioBase}";
        }
    }
}
