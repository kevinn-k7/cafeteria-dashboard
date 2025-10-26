using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DasboardCafeteria.Models
{
    public class UsuarioModel
    {
        public string Matricula { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string CardUID { get; set; }
        public decimal Saldo { get; set; }
    }
}