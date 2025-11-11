using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio1
{
    public class Moto : Vehiculo
    {
        protected int Cilindrada { get; set; }

        public Moto(int id, string marca, string modelo, int anio, int cilindrada)
            : base(id, marca, modelo, anio)
        {
            Cilindrada = cilindrada;
        }

        public override void MostrarDatos()
        {
            Console.WriteLine($"[MOTO] ID: {Id}, Marca: {Marca}, Modelo: {Modelo}, Año: {Anio}, Cilindrada: {Cilindrada}cc");
        }

    }
}
