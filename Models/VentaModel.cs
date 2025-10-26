using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DasboardCafeteria.Models
{
    public class VentaModel
    {
        public int VentaID { get; set; }
        public string Usuario { get; set; }
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
        public System.DateTime Fecha { get; set; }
    }
}