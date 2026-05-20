using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class PedidoNormal : Pedido
    {
        public PedidoNormal(decimal valorTotal) : base(valorTotal)
        {
            Entrega = 10;
        }
    }
}