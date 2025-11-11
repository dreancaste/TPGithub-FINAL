using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio5
{
    public abstract class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public Persona(int id, string nombre, int edad)
        {
            Id = id;
            Nombre = nombre;
            Edad = edad;
        }

        public abstract string ObtenerTipo();
        public abstract string ObtenerInfoExtra();

        public override string ToString()
        {
            return $"{Id} - {Nombre} ({Edad} años)";
        }
    }
}
