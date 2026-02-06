using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TiendaSOAP.datos
{
    public class Pedido
    {
        public int pedidoId;
        public int usuarioId;
        public DateTime fechaPedido;
        public string estado;
    }
}