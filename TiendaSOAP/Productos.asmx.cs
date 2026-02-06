using System;
using System.Collections.Generic;
using System.Web.Services;
using MySql.Data.MySqlClient;
using System.Xml.Serialization;
using System.IO;
using TiendaSOAP.conexion;  // Referencia a tu carpeta conexion
using TiendaSOAP.datos;     // Referencia a tu carpeta datos

namespace TiendaSOAP
{
    /// <summary>
    /// Servicio web para gestionar los Productos
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class Productos : System.Web.Services.WebService
    {

        [WebMethod]
        public string BuscarProductos()
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            List<Producto> listaProductos = new List<Producto>();

            using (oMySqlConnection)
            {
                try
                {
                    string query = "SELECT productoId, nombre, descripcion, precio, stock, categoriaId FROM productos";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Producto prod = new Producto();
                                prod.productoId = Convert.ToInt32(reader["productoId"]);
                                prod.nombre = reader["nombre"].ToString();
                                prod.descripcion = reader["descripcion"].ToString();
                                prod.precio = Convert.ToDecimal(reader["precio"]);
                                prod.stock = Convert.ToInt32(reader["stock"]);
                                prod.categoriaId = Convert.ToInt32(reader["categoriaId"]);

                                listaProductos.Add(prod);
                            }
                        }
                    }

                    if (listaProductos.Count == 0) return "<Productos />";

                    XmlSerializer serializer = new XmlSerializer(typeof(List<Producto>));
                    using (StringWriter sw = new StringWriter())
                    {
                        serializer.Serialize(sw, listaProductos);
                        return sw.ToString();
                    }
                }
                catch (Exception ex)
                {
                    return "ERROR REAL: " + ex.Message + " | " + ex.InnerException?.Message;
                }
            }
        }

        [WebMethod]
        public string CrearProducto(string nombre, string descripcion, decimal precio, int stock, int categoriaId)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                try
                {
                    string query = "INSERT INTO productos (nombre, descripcion, precio, stock, categoriaId) VALUES (@nombre, @descripcion, @precio, @stock, @categoriaId)";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@categoriaId", categoriaId);

                        cmd.ExecuteNonQuery();
                    }

                    return "<Respuesta>Producto creado correctamente</Respuesta>";
                }
                catch (Exception ex)
                {
                    return "ERROR REAL: " + ex.Message + " | " + ex.InnerException?.Message;
                }
            }
        }

        [WebMethod]
        public string ModificarProducto(int id, string nombre, string descripcion, decimal precio, int stock, int categoriaId)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                try
                {
                    string query = "UPDATE productos SET nombre=@nombre, descripcion=@descripcion, precio=@precio, stock=@stock, categoriaId=@categoriaId WHERE productoId=@id";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@categoriaId", categoriaId);
                        cmd.Parameters.AddWithValue("@id", id);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0) return "<Respuesta>Producto modificado correctamente</Respuesta>";
                        else return "<Respuesta>No se encontró el producto para modificar</Respuesta>";
                    }
                }
                catch (Exception ex)
                {
                    return "ERROR REAL: " + ex.Message + " | " + ex.InnerException?.Message;
                }
            }
        }

        [WebMethod]
        public string BorrarProducto(int id)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                try
                {
                    string query = "DELETE FROM productos WHERE productoId = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0) return "<Respuesta>Producto borrado correctamente</Respuesta>";
                        else return "<Respuesta>No se encontró el producto para borrar</Respuesta>";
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