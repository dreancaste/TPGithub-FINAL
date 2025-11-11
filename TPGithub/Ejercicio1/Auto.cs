using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio1
{
    public class Auto : Vehiculo
    {
        protected int CantidadPuertas { get; set; }

        public Auto(int id, string marca, string modelo, int anio, int puertas)
            : base(id, marca, modelo, anio)
        {
            CantidadPuertas = puertas;
        }

        public override void MostrarDatos()
        {
            Console.WriteLine($"[AUTO] ID: {Id}, Marca: {Marca}, Modelo: {Modelo}, Año: {Anio}, Puertas: {CantidadPuertas}");
        }
    }
}
