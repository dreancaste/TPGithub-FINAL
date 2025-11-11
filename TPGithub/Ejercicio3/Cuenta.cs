using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPGithub.Ejercicio3
{
    public abstract class Cuenta
    {
        public int NumeroCuenta { get; set; }
        public string Titular { get; set; }
        public double Saldo { get; protected set; }

        public Cuenta(int numero, string titular, double saldoInicial)
        {
            NumeroCuenta = numero;
            Titular = titular;
            Saldo = saldoInicial;
        }

        public virtual void Depositar(double monto)
        {
            if (monto > 0)
                Saldo += monto;
        }

        public abstract bool Extraer(double monto);

        public abstract void ActualizarSaldo();

        public override string ToString()
        {
            return $"{NumeroCuenta} - {Titular} | Saldo: ${Saldo:0.00}";
        }

        public abstract string ObtenerTipo();
    }
}
