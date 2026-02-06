using System;
using System.Collections.Generic;
using System.Web.Services;
using MySql.Data.MySqlClient;
using System.Xml.Serialization;
using System.IO;
// IMPORTANTE: Estas dos líneas conectan con tus carpetas
using TiendaSOAP.conexion;
using TiendaSOAP.datos;

namespace TiendaSOAP
{
    /// <summary>
    /// Servicio web para gestionar Pedidos usando DetallePedidoVista
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]

    public class Pedidos : System.Web.Services.WebService
    {
        // ---------------------------------------------------------
        // 1. CREAR PEDIDO (Adaptado para usar DetallePedidoVista)
        // ---------------------------------------------------------
        [WebMethod]
        public string CrearPedido(int usuarioId, List<DetallePedidoVista> listaProductos)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            // Usamos 'using' para asegurar que la conexión se cierre al terminar
            using (oMySqlConnection)
            {
                oMySqlConnection.Open();

                // Iniciamos la transacción: Todo o nada.
                MySqlTransaction transaccion = oMySqlConnection.BeginTransaction();

                try
                {
                    // PASO A: INSERTAR LA CABECERA (Tabla Pedidos)
                    // Insertamos y pedimos el ID que se acaba de generar (LAST_INSERT_ID)
                    string queryPedido = "INSERT INTO pedidos (usuarioId, fechaPedido, estado) VALUES (@uid, NOW(), 'Pendiente'); SELECT LAST_INSERT_ID();";

                    int idPedidoGenerado = 0;

                    using (MySqlCommand cmd = new MySqlCommand(queryPedido, oMySqlConnection, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@uid", usuarioId);
                        // ExecuteScalar devuelve el primer dato (el ID generado)
                        idPedidoGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // PASO B: INSERTAR LOS DETALLES (Recorremos la lista que nos envían)
                    string queryDetalle = "INSERT INTO detallepedidos (pedidoId, productoId, cantidad, precioUnitario) VALUES (@pedId, @prodId, @cant, @precio)";

                    foreach (DetallePedidoVista item in listaProductos)
                    {
                        using (MySqlCommand cmdDetalle = new MySqlCommand(queryDetalle, oMySqlConnection, transaccion))
                        {
                            // Asignamos los valores usando el objeto DetallePedidoVista
                            cmdDetalle.Parameters.AddWithValue("@pedId", idPedidoGenerado);
                            cmdDetalle.Parameters.AddWithValue("@prodId", item.productoId);
                            cmdDetalle.Parameters.AddWithValue("@cant", item.cantidad);
                            cmdDetalle.Parameters.AddWithValue("@precio", item.precioUnitario);

                            cmdDetalle.ExecuteNonQuery();
                        }
                    }

                    // PASO C: CONFIRMAR LA TRANSACCIÓN (Guardar cambios)
                    transaccion.Commit();

                    return "<Respuesta>Pedido #" + idPedidoGenerado + " creado exitosamente</Respuesta>";
                }
                catch (Exception ex)
                {
                    // Si algo falla, deshacemos todo
                    transaccion.Rollback();
                    return "ERROR REAL: " + ex.Message;
                }
            }
        }

        // ---------------------------------------------------------
        // 2. LISTAR PEDIDOS POR USUARIO
        // ---------------------------------------------------------
        [WebMethod]
        public string ObtenerPedidosPorUsuario(int usuarioId)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            List<Pedido> listaPedidos = new List<Pedido>();

            using (oMySqlConnection)
            {
                try
                {
                    string query = "SELECT pedidoId, usuarioId, fechaPedido, estado FROM pedidos WHERE usuarioId = @uid";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@uid", usuarioId);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Pedido p = new Pedido();
                                p.pedidoId = Convert.ToInt32(reader["pedidoId"]);
                                p.usuarioId = Convert.ToInt32(reader["usuarioId"]);
                                p.fechaPedido = Convert.ToDateTime(reader["fechaPedido"]);
                                p.estado = reader["estado"].ToString();

                                listaPedidos.Add(p);
                            }
                        }
                    }

                    if (listaPedidos.Count == 0) return "<Pedidos />";

                    // Convertimos la lista a XML
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Pedido>));
                    using (StringWriter sw = new StringWriter())
                    {
                        serializer.Serialize(sw, listaPedidos);
                        return sw.ToString();
                    }
                }
                catch (Exception ex)
                {
                    return "ERROR REAL: " + ex.Message;
                }
            }
        }

        // ---------------------------------------------------------
        // 3. ACTUALIZAR ESTADO DEL PEDIDO
        // ---------------------------------------------------------
        [WebMethod]
        public string ActualizarEstadoPedido(int pedidoId, string nuevoEstado)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                try
                {
                    string query = "UPDATE pedidos SET estado = @estado WHERE pedidoId = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                        cmd.Parameters.AddWithValue("@id", pedidoId);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0) return "<Respuesta>Estado actualizado correctamente</Respuesta>";
                        else return "<Respuesta>No se encontró el pedido</Respuesta>";
                    }
                }
                catch (Exception ex)
                {
                    return "ERROR REAL: " + ex.Message;
                }
            }
        }
    }
}