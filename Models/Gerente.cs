using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class Gerente : Funcionario
    {
        public Gerente(decimal salario)
        {
            Salario = salario;
            Bonus = (Salario * 20) / 100;
        }
    }
}