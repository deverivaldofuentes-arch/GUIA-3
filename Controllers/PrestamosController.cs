using BibliotecaPrestamos.Models;
using BibliotecaPrestamos.Services;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaPrestamos.Controllers;

public class PrestamosController : Controller
{
    private readonly IPrestamoService _servicio;

    public PrestamosController(IPrestamoService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public IActionResult Index(string? busqueda)
    {
        ViewBag.Busqueda = busqueda ?? "";
        ViewBag.TotalVencidos = _servicio.ContarVencidos();
        return View(_servicio.ObtenerTodos(busqueda));
    }

    [HttpGet]
    public IActionResult Create()
    {
        var modelo = new Prestamo
        {
            FechaPrestamo = DateTime.Today,
            FechaDevolucion = DateTime.Today.AddDays(7)
        };
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Prestamo prestamo)
    {
        // IValidatableObject ejecuta las reglas cruzadas también en el servidor.
        if (!ModelState.IsValid)
            return View(prestamo);

        _servicio.Agregar(prestamo);
        TempData["Mensaje"] = "El préstamo se registró correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
