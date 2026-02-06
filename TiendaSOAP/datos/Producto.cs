using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TiendaSOAP.datos
{
    public class Producto
    {
        public int productoId;
        public string nombre;
        public string descripcion;
        public decimal precio;
        public int stock;
        public int categoriaId; // Para saber a qué categoría pertenece
    }
}