using Microsoft.AspNetCore.Mvc;
using POO.Models;

namespace POO.Controllers
{
    public class VentasController : Controller
    {
     private static List<Productos> productos = new List<Productos>();
     private static Empresa empresa = new Empresa();
     public IActionResult Ventas()
      {
       ViewBag.TotalVentas = productos.Sum(p => p.TotalVenta);
       return View(productos);
      }
     [HttpPost]
     public IActionResult AgregarVenta(string nombre, string nit, string nombreProducto, int cantidad, decimal precio)
      {
       if (string.IsNullOrEmpty(empresa.nombre) || string.IsNullOrEmpty(empresa.nit))
        {
         empresa.nombre = nombre;
         empresa.nit = nit;
        }
        var producto = new Productos
         {
          nit = nit,
          nombre = nombre,
          nombreProducto = nombreProducto,
          cantidad = cantidad,
          precio = precio
         };
        productos.Add(producto);
        return RedirectToAction("Ventas");
      }
    }
}
