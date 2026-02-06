using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MySql.Data.MySqlClient;

namespace TiendaSOAP.conexion
{
    public class Conexion: IDisposable
    {
        string connString = "Server=localhost;Database=tiendasoap;Uid=root;Pwd=;";
        MySqlConnection conexion;

        public Conexion()
        {
            conexion = new MySqlConnection(connString);
            conexion.Open();
        }
        public MySqlConnection Conector()
        {
            return conexion;
        }

        public void Dispose()
        {
            conexion.Close();
            conexion.Dispose();
        }
    }
    
}