using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class Arqueiro : Personagem
    {
        public int QuantidadeDeFlechas { get; set; }

        public Arqueiro(string pNome, int pAtaque, int pQtdFlechas) : base(pNome, pAtaque)
        {
            QuantidadeDeFlechas = pQtdFlechas;
        }
    }
}