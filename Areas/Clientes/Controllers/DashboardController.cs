using Microsoft.AspNetCore.Mvc;

namespace Front_Admin.Areas.Clientes.Controllers
{
    [Area("Clientes")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            // Puedes pasar el mensaje de bienvenida que guardamos en TempData
            ViewData["WelcomeMessage"] = TempData["ClientMessage"]?.ToString() ?? "Bienvenido al Panel de Clientes.";
            return View();
        }
    }
}
