using System;

namespace TiendaSOAP.datos
{
    public class DetallePedidoVista
    {
        public int productoId;
        public string nombreProducto; // <--- Esto es lo nuevo, para ver el nombre
        public int cantidad;
        public decimal precioUnitario;
        public decimal subtotal;      // Opcional: Para mostrar precio * cantidad
    }
}