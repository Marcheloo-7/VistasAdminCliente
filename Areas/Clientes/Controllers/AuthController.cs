using Front_Admin.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;
using Front_Admin.Services;

namespace Front_Admin.Areas.Clientes.Controllers
{
    [Area("Clientes")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        // Inyección del servicio de autenticación
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // GET: Muestra la vista de login de clientes (/Clientes/Auth/Login)
        public IActionResult Login()
        {
            // Reutiliza el LoginViewModel
            return View(new LoginViewModel());
        }

        // POST: Procesa el Login de Clientes
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Mapeo de ViewModel a Request Model
            var request = new LoginRequest { Email = model.Email, Password = model.Password };

            try
            {
                // Llamada limpia al servicio centralizado
                string tokenResponse = await _authService.LoginAsync(request);

                // 🔑 Aquí se manejaría la deserialización y el almacenamiento del token

                // Mensaje especial para el Dashboard de Clientes
                TempData["ClientMessage"] = "Bienvenido, este es el panel de Clientes.";

                // Redirige al Home/Index DENTRO del área "Clientes"
                return RedirectToAction("Index", "Dashboard", new { area = "Clientes" });
            }
            catch (Exception ex)
            {
                // Muestra el mensaje de error que lanza el servicio (incluyendo el error de la API)
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }
    }
}
