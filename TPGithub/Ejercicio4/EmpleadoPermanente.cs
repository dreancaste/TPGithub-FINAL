using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio4
{
    public class EmpleadoPermanente : Empleado
    {
        public int AniosAntiguedad { get; set; }

        public EmpleadoPermanente(int id, string nombre, string apellido, double sueldoBase, int aniosAntiguedad)
            : base(id, nombre, apellido, sueldoBase)
        {
            AniosAntiguedad = aniosAntiguedad;
        }

        public override double CalcularSueldo()
        {
            double extra = SueldoBase * 0.05 * AniosAntiguedad;
            return SueldoBase + extra;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Permanente - Antigüedad: {AniosAntiguedad} años | Sueldo total: ${CalcularSueldo()}";
        }

    }
}
