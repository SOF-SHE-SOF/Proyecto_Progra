using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProyectoProgra.Filtros;
using ProyectoProgra.Models;

namespace ProyectoProgra.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [ValidarSesion]
        public IActionResult Index()
        {
            return View();
        }

        [ValidarSesion]
        public IActionResult AcercaDe()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
