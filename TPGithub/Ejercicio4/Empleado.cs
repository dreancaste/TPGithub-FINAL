using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio4
{
    public abstract class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public double SueldoBase { get; set; }

        public Empleado(int id, string nombre, string apellido, double sueldoBase)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            SueldoBase = sueldoBase;
        }

        public abstract double CalcularSueldo();

        public override string ToString()
        {
            return $"{Id} - {Nombre} {Apellido} | Sueldo Base: ${SueldoBase}";
        }
    }
}
