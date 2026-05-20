using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class Pedido
    {
        public decimal ValorTotal { get; set; }
        public decimal Entrega { get; set; }

        public Pedido(decimal valorTotal)
        {
            ValorTotal = valorTotal;
        }

        public decimal CalcularEntrega()
        {
            return ValorTotal + Entrega;
        }
    }
}