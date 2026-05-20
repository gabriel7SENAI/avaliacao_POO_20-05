using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class Diretor : Professor
    {
        public override void Apresentar()
        {
            Console.WriteLine($"Sou o Diretor, me chamo {Nome}, tenho {Idade} anos e salário de R${Salario:F2}");
        }
    }
}