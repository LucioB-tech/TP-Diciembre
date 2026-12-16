using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PrimerProyecto.Models;

namespace PrimerProyecto.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        BD bd = new BD();
        ViewBag.lista = bd.ObtenerBicicletas();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult CrearAlquiler(string nombre, int Id, int cantHoras )

    {
      BD bd = new BD();
      bd.AgregarAlquiler(nombre, Id, cantHoras);
      return View("Index");
    }
         

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
