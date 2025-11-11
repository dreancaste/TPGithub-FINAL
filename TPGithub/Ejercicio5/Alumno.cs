using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio5
{
    public class Alumno : Persona
    {
        public int Legajo { get; set; }
        public double Promedio { get; set; }

        public Alumno(int id, string nombre, int edad, int legajo, double promedio)
            : base(id, nombre, edad)
        {
            Legajo = legajo;
            Promedio = promedio;
        }

        public override string ObtenerTipo() => "Alumno";

        public override string ObtenerInfoExtra()
        {
            return $"Legajo: {Legajo}, Promedio: {Promedio:0.00}";
        }
    }
}
