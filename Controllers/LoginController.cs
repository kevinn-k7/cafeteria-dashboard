using DasboardCafeteria.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DasboardCafeteria.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }

        // Procesa el login
        [HttpPost]
        public ActionResult Index(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // 🔹 Aquí se consumirá el servicio web real (cuando lo tengas)
            // Por ahora simulamos dos usuarios:
            if (model.Correo == "admin@uni.mx" && model.Contrasena == "admin123")
            {
                Session["Usuario"] = new UsuarioSesion
                {
                    UsuarioID = 1,
                    Nombre = "Administrador",
                    Rol = "Admin"
                };
                return RedirectToAction("Index", "Admin");
            }
            else if (model.Correo == "alumno@uni.mx" && model.Contrasena == "user123")
            {
                Session["Usuario"] = new UsuarioSesion
                {
                    UsuarioID = 2,
                    Nombre = "Juan Pérez",
                    Rol = "Usuario",
                    Saldo = 80.00m
                };
                return RedirectToAction("Index", "Usuario");
            }
            else
            {
                ViewBag.Error = "Correo o contraseña incorrectos";
                return View(model);
            }
        }

        // Cerrar sesión
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}