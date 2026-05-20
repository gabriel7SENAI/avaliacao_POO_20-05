using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class Guerreiro : Personagem
    {
        public bool Espada { get; set; }

        public Guerreiro(string pNome, int pAtaque) : base(pNome, pAtaque)
        {
            Espada = true;
        }
    }
}