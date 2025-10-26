using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DasboardCafeteria.Models
{
    public class LoginModel
    {
        public string Correo { get; set; }     
        public string Contrasena { get; set; }
    }
    public class UsuarioSesion
    {
        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string Rol { get; set; } // "Admin" o "Usuario"
        public decimal Saldo { get; set; }
    }
}