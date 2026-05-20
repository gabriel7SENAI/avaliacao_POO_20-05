using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class PedidoExpresso : Pedido
    {
        public PedidoExpresso(decimal valorTotal) : base(valorTotal)
        {
            Entrega = 25;
        }
    }
}