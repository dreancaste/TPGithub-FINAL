using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio5
{
    public class Profesor : Persona
    {
        public string Materia { get; set; }
        public double Sueldo { get; set; }

        public Profesor(int id, string nombre, int edad, string materia, double sueldo)
            : base(id, nombre, edad)
        {
            Materia = materia;
            Sueldo = sueldo;
        }

        public override string ObtenerTipo() => "Profesor";

        public override string ObtenerInfoExtra()
        {
            return $"Materia: {Materia}, Sueldo: ${Sueldo:0.00}";
        }
    }
}
