using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI.WebControls;
using TiendaSOAP.conexion;
using System.Xml.Serialization;
using TiendaSOAP.datos;
using System.IO;
using System.Collections;


namespace TiendaSOAP
{
    /// <summary>
    /// Descripción breve de Categorias
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class Categorias : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld()
        {
            return "Hola a todos";
        }
        [WebMethod]
        public string CrearCategoria(string nombre)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                try
                {
                    string query = "INSERT INTO categorias (nombreCategoria) VALUES (@nombre)";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);

                        cmd.ExecuteNonQuery();
                    }

                    
                    return "<Respuesta>Categoría creada correctamente</Respuesta>";
                }
                catch (Exception ex)
                {
                    return "ERROR REAL: " + ex.Message + " | " + ex.InnerException?.Message;
                }
            }
        }
        [WebMethod]
        public string LeerCategoria(int id)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            List<Categoria> listaCategorias = new List<Categoria>();

            using (oMySqlConnection)
            {
                try
                {
                    string query = "SELECT categoriaId, nombreCategoria FROM categorias WHERE categoriaId = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        
                        cmd.Parameters.AddWithValue("@id", id);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            
                            if (reader.Read())
                            {
                                Categoria cat = new Categoria();
                                cat.categoriaId = Convert.ToInt32(reader["categoriaId"]);
                                cat.nombreCategoria = reader["nombreCategoria"].ToString();
                                listaCategorias.Add(cat);
                            }
                        }
                    }

                    
                    if (listaCategorias.Count == 0) return "<Categorias />";

                    XmlSerializer serializer = new XmlSerializer(typeof(List<Categoria>));
                    using (StringWriter sw = new StringWriter())
                    {
                        serializer.Serialize(sw, listaCategorias);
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
        public string ActualizarCategoria(int id, string nombre)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                try
                {
                    string query = "UPDATE categorias SET nombreCategoria = @nombre WHERE categoriaId = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@id", id);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            return "<Respuesta>Actualizado Correctamente</Respuesta>";
                        }
                        else
                        {
                            return "<Respuesta>No se encontró la categoría para actualizar</Respuesta>";
                        }
                    }
                }
                catch (Exception ex)
                {
                    return "ERROR REAL: " + ex.Message + " | " + ex.InnerException?.Message;
                }
            }
        }
        [WebMethod]
        public string BorrarCategoria(int id)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                try
                {
                    string query = "DELETE FROM categorias WHERE categoriaId = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            return "<Respuesta>Categoría borrada correctamente</Respuesta>";
                        }
                        else
                        {
                            return "<Respuesta>No se encontró la categoría para borrar</Respuesta>";
                        }
                    }
                }
                catch (Exception ex)
                {
                    return "ERROR REAL: " + ex.Message + " | " + ex.InnerException?.Message;
                }
            }
        }
        [WebMethod]
        public string BuscarCategoria()
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();
            
            List<Categoria> listaCategorias = new List<Categoria>();

            using (oMySqlConnection)
            {
                try
                {
                    
                    string query = "SELECT categoriaId, nombreCategoria FROM categorias";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //como pasar a xml
                                Categoria cat = new Categoria();
                                cat.categoriaId = Convert.ToInt32(reader["categoriaId"]);
                                cat.nombreCategoria = reader["nombreCategoria"].ToString();
                                listaCategorias.Add(cat);
                            }
                        }
                    }
                    if (listaCategorias.Count == 0) return "<Categorias />";
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Categoria>));
                    using (StringWriter sw = new StringWriter())
                    {
                        serializer.Serialize(sw, listaCategorias);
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
