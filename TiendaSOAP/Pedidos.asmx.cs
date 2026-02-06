using System;
using System.Collections.Generic;
using System.Web.Services;
using MySql.Data.MySqlClient;
using System.Xml.Serialization;
using System.IO;
using TiendaSOAP.conexion;
using TiendaSOAP.datos;

namespace TiendaSOAP
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]

    public class Pedidos : System.Web.Services.WebService
    {
        // ---------------------------------------------------------
        // 1. CREAR PEDIDO (LA VERSIÓN SENCILLA ES AHORA LA PRINCIPAL)
        // ---------------------------------------------------------
        [WebMethod]
        public string CrearPedido(int usuarioId, int productoId, int cantidad)
        {
            decimal precioReal = 0;

            // PASO 1: Buscamos el precio real del producto en la BD
            Conexion oconexion = new Conexion();

            using (MySqlConnection conn = oconexion.Conector())
            {
                // Protección de conexión
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    conn.Open();
                }

                string queryPrecio = "SELECT precio FROM productos WHERE productoId = @pid";

                using (MySqlCommand cmd = new MySqlCommand(queryPrecio, conn))
                {
                    cmd.Parameters.AddWithValue("@pid", productoId);
                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null)
                    {
                        precioReal = Convert.ToDecimal(resultado);
                    }
                    else
                    {
                        return "ERROR: El producto ID " + productoId + " no existe.";
                    }
                }
            }

            // PASO 2: Preparamos la lista interna
            // Aunque sea un solo producto, el motor interno espera una lista
            List<DetallePedidoVista> listaInterna = new List<DetallePedidoVista>();

            DetallePedidoVista item = new DetallePedidoVista();
            item.productoId = productoId;
            item.cantidad = cantidad;
            item.precioUnitario = precioReal; // Precio seguro sacado de la BD

            listaInterna.Add(item);

            // PASO 3: Llamamos al motor interno que hace la transacción
            return ProcesarPedidoInterno(usuarioId, listaInterna);
        }

        // ---------------------------------------------------------
        // MOTOR INTERNO (Antes se llamaba CrearPedido)
        // Este método hace el trabajo duro de guardar en SQL
        // ---------------------------------------------------------
        [WebMethod] // Lo dejamos webmethod por si en el futuro quieres pasar listas grandes
        public string ProcesarPedidoInterno(int usuarioId, List<DetallePedidoVista> listaProductos)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                if (oMySqlConnection.State != System.Data.ConnectionState.Open)
                {
                    oMySqlConnection.Open();
                }

                // Iniciamos la transacción
                MySqlTransaction transaccion = oMySqlConnection.BeginTransaction();

                try
                {
                    // A: INSERTAR CABECERA
                    string queryPedido = "INSERT INTO pedidos (usuarioId, fechaPedido, estado) VALUES (@uid, NOW(), 'Pendiente'); SELECT LAST_INSERT_ID();";

                    int idPedidoGenerado = 0;

                    using (MySqlCommand cmd = new MySqlCommand(queryPedido, oMySqlConnection, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@uid", usuarioId);
                        idPedidoGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // B: INSERTAR DETALLES
                    foreach (var item in listaProductos)
                    {
                        string queryDetalle = "INSERT INTO detallepedidos (pedidoId, productoId, cantidad, precioUnitario) VALUES (@pid, @prodId, @cant, @precio)";

                        using (MySqlCommand cmdDetalle = new MySqlCommand(queryDetalle, oMySqlConnection, transaccion))
                        {
                            cmdDetalle.Parameters.AddWithValue("@pid", idPedidoGenerado);
                            cmdDetalle.Parameters.AddWithValue("@prodId", item.productoId);
                            cmdDetalle.Parameters.AddWithValue("@cant", item.cantidad);
                            cmdDetalle.Parameters.AddWithValue("@precio", item.precioUnitario);

                            cmdDetalle.ExecuteNonQuery();
                        }
                    }

                    transaccion.Commit();
                    return "<Exito>Pedido #" + idPedidoGenerado + " creado correctamente.</Exito>";
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    return "<Error>Fallo al crear pedido: " + ex.Message + "</Error>";
                }
            }
        }

        // ---------------------------------------------------------
        // 2. LISTAR PEDIDOS
        // ---------------------------------------------------------
        [WebMethod]
        public string ObtenerPedidosPorUsuario(int usuarioId)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();
            List<Pedido> listaPedidos = new List<Pedido>();

            using (oMySqlConnection)
            {
                if (oMySqlConnection.State != System.Data.ConnectionState.Open) conn.Open(); // Pequeña corrección rápida si copias: oMySqlConnection.Open()

                if (oMySqlConnection.State != System.Data.ConnectionState.Open)
                {
                    oMySqlConnection.Open();
                }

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
        // 3. ACTUALIZAR ESTADO
        // ---------------------------------------------------------
        [WebMethod]
        public string ActualizarEstadoPedido(int pedidoId, string nuevoEstado)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                if (oMySqlConnection.State != System.Data.ConnectionState.Open)
                {
                    oMySqlConnection.Open();
                }

                try
                {
                    string query = "UPDATE pedidos SET estado = @estado WHERE pedidoId = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                        cmd.Parameters.AddWithValue("@id", pedidoId);

                        int filas = cmd.ExecuteNonQuery();
                        if (filas > 0) return "<Respuesta>Estado actualizado</Respuesta>";
                        else return "<Respuesta>Pedido no encontrado</Respuesta>";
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