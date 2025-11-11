using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio3
{
    public class CuentaCorriente : Cuenta
    {
        public double LimiteDescubierto { get; set; }

        public CuentaCorriente(int numero, string titular, double saldo, double limiteDescubierto)
            : base(numero, titular, saldo)
        {
            LimiteDescubierto = limiteDescubierto;
        }

        public override bool Extraer(double monto)
        {
            if (Saldo + LimiteDescubierto >= monto)
            {
                Saldo -= monto;
                return true;
            }
            return false;
        }

        public override void ActualizarSaldo()
        {
        }

        public override string ObtenerTipo() => "Cuenta Corriente";

        public override string ToString()
        {
            return base.ToString() + $" | Límite: ${LimiteDescubierto:0.00}";
        }
    }
}
