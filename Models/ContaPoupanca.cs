using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class ContaPoupanca : ContaBancaria
    {
        public void RendimentoMensal()
        {
            Saldo += (Saldo * 5) / 100;
        }
    }
}