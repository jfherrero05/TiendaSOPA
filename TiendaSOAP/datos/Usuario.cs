using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TiendaSOAP.datos
{
    public class Usuario
    {
        public int usuarioId;
        public string nombreUsuario;
        public string nombre;
        public string apellido;
        public string email;
        // Nota: Por seguridad, normalmente NO devolvemos la contraseña en el XML al buscar.
    }
}