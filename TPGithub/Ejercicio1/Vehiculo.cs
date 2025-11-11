using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio1
{
    public abstract class Vehiculo
    {
        protected int Id { get; set; }
        protected string Marca { get; set; }
        protected string Modelo { get; set; }
        protected int Anio { get; set; }

        public Vehiculo(int id, string marca, string modelo, int anio)
        {
            Id = id;
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        public virtual void MostrarDatos()
        {
            Console.WriteLine($"ID: {Id}, Marca: {Marca}, Modelo: {Modelo}, Año: {Anio}");
        }
    }
}
