using DasboardCafeteria.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace DasboardCafeteria.Controllers

{
    public class AdminController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        //Lista de productos simulados
        private static List<ProductoModel> productos = new List<ProductoModel>
        {
            new ProductoModel { ProductoID = 1, Nombre = "Café Americano", Categoria= "Bebidas", Precio = 25.00m, Stock = 30 },
            new ProductoModel { ProductoID = 2, Nombre = "Torta de Jamón", Categoria= "Comidas", Precio = 35.00m, Stock = 15 },
            new ProductoModel { ProductoID = 3, Nombre = "Agua 600ml", Categoria= "Bebidas", Precio = 12.00m, Stock = 50 }
        };

        //Historial de ventas simulado
        private static List<VentaModel> ventas = new List<VentaModel>
        {
            new VentaModel { VentaID = 1, Usuario = "Juan Pérez", Producto = "Café Americano", Cantidad = 1, Total = 25.00m, Fecha = DateTime.Now.AddDays(-1) },
            new VentaModel { VentaID = 2, Usuario = "Ana López", Producto = "Torta de Jamón", Cantidad = 2, Total = 70.00m, Fecha = DateTime.Now.AddDays(-2) },
            new VentaModel { VentaID = 3, Usuario = "Luis García", Producto = "Agua 600ml", Cantidad = 1, Total = 12.00m, Fecha = DateTime.Now.AddDays(-3) }
        };

        // 💳 Recargas simuladas
        private static List<RecargaModel> recargas = new List<RecargaModel>
        {
            new RecargaModel { RecargaID = 1, Usuario = "Juan Pérez", Monto = 100.00m, Metodo = "Efectivo", Fecha = DateTime.Now.AddDays(-3) },
            new RecargaModel { RecargaID = 2, Usuario = "Ana López", Monto = 150.00m, Metodo = "Transferencia", Fecha = DateTime.Now.AddDays(-2) },
            new RecargaModel { RecargaID = 3, Usuario = "Luis García", Monto = 50.00m, Metodo = "Tarjeta", Fecha = DateTime.Now.AddDays(-1) }
        };

        // 🔸 Mostrar productos
        public ActionResult Productos()
        {
            return View(productos);
        }

        // 🔸 Mostrar formulario para agregar nuevo producto
        public ActionResult AgregarProducto()
        {
            return View();
        }

        // 🔸 Recibir datos del formulario y agregar a la lista
        [HttpPost]
        public ActionResult AgregarProducto(ProductoModel nuevoProducto)
        {
            if (ModelState.IsValid)
            {
                nuevoProducto.ProductoID = productos.Count + 1;
                productos.Add(nuevoProducto);
                ViewBag.Mensaje = "✅ Producto agregado exitosamente.";
                return RedirectToAction("Productos");
            }

            return View(nuevoProducto);
        }

        // 🔹 EDITAR producto (GET)
        public ActionResult Editar(int id)
        {
            var producto = productos.FirstOrDefault(p => p.ProductoID == id);
            if (producto == null)
                return HttpNotFound();

            return View(producto);
        }

        // 🔹 EDITAR producto (POST)
        [HttpPost]
        public ActionResult Editar(ProductoModel actualizado)
        {
            var producto = productos.FirstOrDefault(p => p.ProductoID == actualizado.ProductoID);
            if (producto == null)
                return HttpNotFound();

            producto.Nombre = actualizado.Nombre;
            producto.Precio = actualizado.Precio;
            producto.Stock = actualizado.Stock;

            return RedirectToAction("Productos");
        }

        // 🔹 ELIMINAR producto (GET)
        public ActionResult Eliminar(int id)
        {
            var producto = productos.FirstOrDefault(p => p.ProductoID == id);
            if (producto == null)
                return HttpNotFound();

            return View(producto);
        }

        // 🔹 ELIMINAR producto (POST)
        [HttpPost, ActionName("Eliminar")]
        public ActionResult ConfirmarEliminar(int id)
        {
            var producto = productos.FirstOrDefault(p => p.ProductoID == id);
            if (producto != null)
            {
                productos.Remove(producto);
            }

            return RedirectToAction("Productos");
        }

        public ActionResult Ventas()
        {
            return View(ventas); // luego puedes simular con transacciones
        }

        public ActionResult Recargas()
        {
            return View(recargas); // luego puedes simular con lista de recargas
        }

        //Generacion de reportes PDF
        public ActionResult Reportes()
        {
            // Datos simulados para las gráficas
            ViewBag.Productos = new List<string> { "Café Americano", "Torta de Jamón", "Agua 600ml" };
            ViewBag.Ventas = new List<int> { 25, 15, 30 };

            return View();
        }


        public ActionResult GenerarReportePDF()
        {
            MemoryStream ms = new MemoryStream();
            Document doc = new Document(PageSize.A4);
            PdfWriter.GetInstance(doc, ms);
            doc.Open();

            // Encabezado
            var titulo = new Paragraph("Reporte Mensual de Ventas - CafeSis",
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16, BaseColor.BLUE));
            titulo.Alignment = Element.ALIGN_CENTER;
            doc.Add(titulo);
            doc.Add(new Paragraph(" "));
            doc.Add(new Paragraph($"Fecha de generación: {DateTime.Now:dd/MM/yyyy HH:mm}\n\n"));

            // Tabla
            PdfPTable table = new PdfPTable(4);
            table.AddCell("Producto");
            table.AddCell("Cantidad Vendida");
            table.AddCell("Total (MXN)");
            table.AddCell("Fecha Última Venta");

            // Datos simulados
            foreach (var v in ventas)
            {
                table.AddCell(v.Producto);
                table.AddCell(v.Cantidad.ToString());
                table.AddCell($"${v.Total}");
                table.AddCell(v.Fecha.ToString("dd/MM/yyyy"));
            }
            doc.Add(table);

            // Pie
            doc.Add(new Paragraph("\nReporte generado automáticamente."));
            doc.Close();

            return File(ms.ToArray(), "application/pdf", "ReporteVentas.pdf");
        }
    }   
}