using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using MySql.Data.MySqlClient;

namespace TiendaSOAP
{
    /// <summary>
    /// Descripción breve de ConexionBaseDatos
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class ConexionBaseDatos : System.Web.Services.WebService
    {
        [WebMethod]
        public string PruebaConexion()
        {
            // 1. Cadena de conexión
            string connString = "Server=localhost;Database=tiendasoap;Uid=root;Pwd=;";

            // Usamos un StringBuilder para acumular los resultados y devolverlos
            string resultado = "";

            using (MySqlConnection conexion = new MySqlConnection(connString))
            {
                try
                {
                    conexion.Open();
                    resultado += "Conexión exitosa. ";

                    string query = "SELECT nombreCategoria FROM categorias"; // Asegúrate que la tabla y columnas existan

                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    {
                        // NOTA: Estabas añadiendo un parámetro @activo que NO usas en la query.
                        // Si tu query no tiene "WHERE activo = @activo", esta línea sobra:
                        // cmd.Parameters.AddWithValue("@activo", 1); 

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Acumulamos los datos en el string de retorno
                                // Asegúrate de que 'id' y 'nombre' existan en tu SELECT o usa los índices
                                // En tu query solo pides 'nombreCategoria', así que reader["id"] daría error.
                                resultado += $" | Cat: {reader["nombreCategoria"]}";
                            }
                        }
                    }
                    return resultado;
                }
                catch (Exception ex)
                {
                    // Devolvemos el error para poder verlo en el navegador
                    return "Error: " + ex.Message;
                }
            }
        }
    }
}