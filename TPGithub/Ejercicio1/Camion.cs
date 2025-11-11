using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio1
{
    public class Camion : Vehiculo
    {
        protected double CapacidadCarga { get; set; }

        public Camion(int id, string marca, string modelo, int anio, double carga)
            : base(id, marca, modelo, anio)
        {
            CapacidadCarga = carga;
        }

        public override void MostrarDatos()
        {
            Console.WriteLine($"[CAMIÓN] ID: {Id}, Marca: {Marca}, Modelo: {Modelo}, Año: {Anio}, Carga: {CapacidadCarga}kg");
        }
    }
}
