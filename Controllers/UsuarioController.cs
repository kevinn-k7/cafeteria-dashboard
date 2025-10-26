using DasboardCafeteria.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DasboardCafeteria.Controllers
{
    public class UsuarioController : Controller
    {
        // GET: Usuario
            // Simula los datos del servicio
            private static UsuarioModel usuario = new UsuarioModel
            {
                Matricula = "2025001",
                Nombre = "Juan Pérez",
                Correo = "juan.perez@uni.mx",
                CardUID = "UID12345",
                Saldo = 85.00m
            };

        // Muestra el formulario de recarga
        public ActionResult Recargar()
        {
            return View();
        }

        // Recibe los datos del formulario
        [HttpPost]
        public ActionResult Recargar(decimal monto)
        {
            // 🔹 Aquí más adelante consumirás el servicio web ASMX
            // Por ahora simulamos una recarga exitosa

            var usuario = new UsuarioModel
            {
                Matricula = "2025001",
                Nombre = "Juan Pérez",
                Correo = "juan.perez@uni.mx",
                CardUID = "UID12345",
                Saldo = 85.00m
            };

            usuario.Saldo += monto; // simula recarga

            ViewBag.Mensaje = $"Recarga exitosa de ${monto} MXN. Nuevo saldo: ${usuario.Saldo}";
            return View(usuario);
        }

        private static List<TransaccionModel> transacciones = new List<TransaccionModel>
        {
            new TransaccionModel { TransaccionID = 1, Usuario = "Juan Pérez", Detalle = "Café y pan", Total = 25.00m, Fecha = System.DateTime.Now.AddDays(-1) },
            new TransaccionModel { TransaccionID = 2, Usuario = "Juan Pérez", Detalle = "Torta", Total = 30.00m, Fecha = System.DateTime.Now.AddDays(-2) }
        };

            private static List<RecargaModel> recargas = new List<RecargaModel>
        {
            new RecargaModel { RecargaID = 1, Usuario = "Juan Pérez", Monto = 100.00m, Metodo = "Efectivo", Fecha = System.DateTime.Now.AddDays(-3) }
        };

            public ActionResult Index()
            {
                return View(usuario);
            }

            public ActionResult Historial()
            {
                return View(transacciones);
            }

            public ActionResult Recargas()
            {
                return View(recargas);
            }

        public ActionResult Menu()
        {
            return View();
        }

    }
}