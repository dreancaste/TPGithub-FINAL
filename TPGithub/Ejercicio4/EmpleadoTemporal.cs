using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio4
{
    public class EmpleadoTemporal : Empleado
    {
        public int HorasTrabajadas { get; set; }
        public double ValorHora { get; set; }

        public EmpleadoTemporal(int id, string nombre, string apellido, double sueldoBase, int horasTrabajadas, double valorHora)
            : base(id, nombre, apellido, sueldoBase)
        {
            HorasTrabajadas = horasTrabajadas;
            ValorHora = valorHora;
        }

        public override double CalcularSueldo()
        {
            return SueldoBase + (HorasTrabajadas * ValorHora);
        }

        public override string ToString()
        {
            return base.ToString() + $" | Temporal - Horas: {HorasTrabajadas} | Sueldo total: ${CalcularSueldo()}";
        }
    }
}
