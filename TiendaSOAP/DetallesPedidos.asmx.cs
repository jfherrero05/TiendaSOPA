using System;
using System.Collections.Generic;
using System.Web.Services;
using MySql.Data.MySqlClient;
using System.Xml.Serialization;
using System.IO;
using TiendaSOAP.conexion;  // Tus conexiones
using TiendaSOAP.datos;     // Tus clases (aquí buscará DetallePedidoVista)

namespace TiendaSOAP
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]

    public class DetallesPedidos : System.Web.Services.WebService
    {
        // ---------------------------------------------------------
        // VER DETALLES DE UN PEDIDO (Con nombres de productos)
        // ---------------------------------------------------------
        [WebMethod]
        public string VerDetalleDePedido(int pedidoId)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            List<DetallePedidoVista> listaDetalles = new List<DetallePedidoVista>();

            using (oMySqlConnection)
            {
                try
                {
                    // Hacemos JOIN con la tabla productos para obtener el nombre
                    string query = @"SELECT d.productoId, p.nombre, d.cantidad, d.precioUnitario 
                                     FROM detallepedidos d
                                     INNER JOIN productos p ON d.productoId = p.productoId
                                     WHERE d.pedidoId = @pid";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@pid", pedidoId);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                DetallePedidoVista detalle = new DetallePedidoVista();

                                detalle.productoId = Convert.ToInt32(reader["productoId"]);
                                detalle.nombreProducto = reader["nombre"].ToString(); // Sacado del JOIN
                                detalle.cantidad = Convert.ToInt32(reader["cantidad"]);
                                detalle.precioUnitario = Convert.ToDecimal(reader["precioUnitario"]);

                                // Calculamos el subtotal al vuelo (Cantidad * Precio)
                                detalle.subtotal = detalle.cantidad * detalle.precioUnitario;

                                listaDetalles.Add(detalle);
                            }
                        }
                    }

                    // Si no hay detalles (el pedido no existe o está vacío)
                    if (listaDetalles.Count == 0) return "<Detalles />";

                    // Serializar a XML
                    XmlSerializer serializer = new XmlSerializer(typeof(List<DetallePedidoVista>));
                    using (StringWriter sw = new StringWriter())
                    {
                        serializer.Serialize(sw, listaDetalles);
                        return sw.ToString();
                    }
                }
                catch (Exception ex)
                {
                    return "ERROR REAL: " + ex.Message + " | " + ex.InnerException?.Message;
                }
            }
        }
    }
}