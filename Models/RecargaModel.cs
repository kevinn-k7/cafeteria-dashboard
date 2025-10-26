using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DasboardCafeteria.Models
{
    public class RecargaModel
    {
        public int RecargaID { get; set; }
        public string Usuario { get; set; }
        public decimal Monto { get; set; }
        public string Metodo { get; set; }
        public DateTime Fecha { get; set; }
    }

}