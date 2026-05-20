using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class ContaBancaria
    {
        public int Numero { get; set; }
        public string Titular { get; set; }
        protected decimal Saldo { get; set; }

        public virtual void Depositar(decimal valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
            }
        }
        public virtual void Sacar(decimal valor)
        {
            if (valor <= Saldo && valor > 0)
            {
                Saldo -= valor;
            }
        }

        public void ExibirSaldo()
        {
            Console.WriteLine($"Saldo: R${Saldo}");
        }
    }
}