using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class Aluno : Pessoa
    {
        public double NotaFinal { get; set; }

        public override void Apresentar()
        {
            Console.WriteLine($"Sou um Aluno, me chamo {Nome}, tenho {Idade} anos e nota {NotaFinal}");
        }
    }
}