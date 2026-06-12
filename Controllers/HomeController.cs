using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP03.Models;

namespace TP03.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        PalabrasAhorcado palabra = new PalabrasAhorcado();
        ViewBag.palabra = palabra.ObtenerPalabra();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult Agregar()
    {
        return View();
    }

    [HttpPost]
    public IActionResult GuardarPalabra(string palabraForm)
    {
        if (!string.IsNullOrEmpty(palabraForm) && palabraForm.Length >= 8)
        {
            BD.InsertarPalabra(palabraForm.ToUpper());
        }

        return RedirectToAction("Index");
    }
}
