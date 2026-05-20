using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace desafio_POO_20_05.Models
{
    public class PedidoInternacional : Pedido
    {
        public PedidoInternacional(decimal valorTotal) : base(valorTotal)
        {
            Entrega = 50;
        }
    }
}