using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DasboardCafeteria.Models
{
    public class TransaccionModel
    {
        public int TransaccionID { get; set; }
        public string Usuario { get; set; }
        public string Detalle { get; set; }
        public decimal Total { get; set; }
        public DateTime Fecha { get; set; }
    }
}