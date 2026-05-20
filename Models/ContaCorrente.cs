using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class ContaCorrente : ContaBancaria
    {
        public override void Sacar(decimal valor)
        {
            decimal taxa = (Saldo * 1) / 100;
            if (valor <= Saldo && valor > 0)
            {
                Saldo -= (valor + taxa);
            }
        }
    }
}