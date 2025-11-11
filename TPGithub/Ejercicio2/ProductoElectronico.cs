using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio2
{
    public class ProductoElectronico : Producto
    {
        public int MesesGarantia { get; set; }

        public ProductoElectronico(int id, string nombre, double precioBase, int mesesGarantia)
            : base(id, nombre, precioBase)
        {
            MesesGarantia = mesesGarantia;
        }

        public override double CalcularPrecioFinal()
        {
            return PrecioBase * (1 + (MesesGarantia * 0.02));
        }

        public override string ToString()
        {
            return base.ToString() +
                   $" | Electrónico - Garantía: {MesesGarantia} meses" +
                   $" | Precio final: ${CalcularPrecioFinal():0.00}";
        }
    }
}
