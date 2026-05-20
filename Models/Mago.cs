using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class Mago : Personagem
    {
        public int Mana { get; set; }

        public Mago(string pNome, int pAtaque, int pMana) : base(pNome, pAtaque)
        {
            Mana = pMana;
        }
    }
}