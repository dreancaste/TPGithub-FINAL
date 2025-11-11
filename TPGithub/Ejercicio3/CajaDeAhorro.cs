using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio3
{
    public class CajaAhorro : Cuenta
    {
        public double TasaInteres { get; set; }

        public CajaAhorro(int numero, string titular, double saldo, double tasaInteres)
            : base(numero, titular, saldo)
        {
            TasaInteres = tasaInteres;
        }

        public override bool Extraer(double monto)
        {
            if (monto <= Saldo)
            {
                Saldo -= monto;
                return true;
            }
            return false;
        }

        public override void ActualizarSaldo()
        {
            Saldo += Saldo * (TasaInteres / 100);
        }

        public override string ObtenerTipo() => "Caja de Ahorro";

        public override string ToString()
        {
            return base.ToString() + $" | Interés: {TasaInteres}%";
        }
    }
}
