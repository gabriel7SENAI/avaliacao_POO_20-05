using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class Personagem
    {
        private int vida;
        public string Nome { get; set; }
        public int Vida
        {
            get => vida; set
            {
                if (value >= 0 && value <= 100)
                {
                    vida = value;
                }
            }
        }
        public int Ataque { get; set; }

        public Personagem(string pNome, int pAtaque)
        {
            Nome = pNome;
            Vida = 100;
            Ataque = pAtaque;
        }

        public void Atacar(Personagem alvo)
        {
            alvo.Vida -= Ataque;
        }
    }
}