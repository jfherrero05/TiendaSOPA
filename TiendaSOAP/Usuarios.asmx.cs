using System;
using System.Collections.Generic;
using System.Web.Services;
using MySql.Data.MySqlClient;
using TiendaSOAP.conexion;
using TiendaSOAP.datos;

namespace TiendaSOAP
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]

    public class Usuarios : System.Web.Services.WebService
    {
        // ---------------------------------------------------------
        // 1. REGISTRAR USUARIO (Adaptado a tu tabla real)
        // ---------------------------------------------------------
        [WebMethod]
        public string RegistrarUsuario(string nombreUsuario, string contrasena, string nombre, string apellido, string email)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                try
                {
                    // 1. Comprobar si el email o el usuario ya existen
                    string checkQuery = "SELECT COUNT(*) FROM usuarios WHERE email = @email OR nombreUsuario = @nUser";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, oMySqlConnection))
                    {
                        checkCmd.Parameters.AddWithValue("@email", email);
                        checkCmd.Parameters.AddWithValue("@nUser", nombreUsuario);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0) return "<Error>El email o nombre de usuario ya existen</Error>";
                    }

                    // 2. Insertar en la base de datos (Usando tus nombres de columna reales)
                    // Fíjate que no ponemos dirección ni teléfono, pero sí fechaRegistro
                    string query = "INSERT INTO usuarios (nombreUsuario, contrasena, nombre, apellido, email, fechaRegistro) VALUES (@nUser, @pass, @nom, @ape, @mail, NOW())";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@nUser", nombreUsuario);
                        cmd.Parameters.AddWithValue("@pass", contrasena); // Columna: contrasena
                        cmd.Parameters.AddWithValue("@nom", nombre);
                        cmd.Parameters.AddWithValue("@ape", apellido);
                        cmd.Parameters.AddWithValue("@mail", email);

                        cmd.ExecuteNonQuery();
                    }

                    return "<Respuesta>Usuario registrado correctamente</Respuesta>";
                }
                catch (Exception ex)
                {
                    return "ERROR REAL: " + ex.Message;
                }
            }
        }

        // ---------------------------------------------------------
        // 2. VALIDAR USUARIO (LOGIN)
        // ---------------------------------------------------------
        [WebMethod]
        public string ValidarUsuario(string email, string contrasena)
        {
            Conexion oconexion = new Conexion();
            MySqlConnection oMySqlConnection = oconexion.Conector();

            using (oMySqlConnection)
            {
                try
                {
                    // Buscamos por email y contrasena
                    string query = "SELECT usuarioId, nombreUsuario FROM usuarios WHERE email = @email AND contrasena = @pass";

                    using (MySqlCommand cmd = new MySqlCommand(query, oMySqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@pass", contrasena);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Devolvemos el ID y el Nombre de Usuario
                                return "<Usuario><Id>" + reader["usuarioId"] + "</Id><NombreUsuario>" + reader["nombreUsuario"] + "</NombreUsuario></Usuario>";
                            }
                            else
                            {
                                return "<Error>Usuario o contraseña incorrectos</Error>";
                            }
                        }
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