using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DasboardCafeteria.Models
{
    public class ProductoModel
    {
        public int ProductoID { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}