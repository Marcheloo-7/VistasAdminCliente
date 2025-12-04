using Front_Admin.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using System.Text;
using Front_Admin.Services;

namespace Front_Admin.Controllers
{
    public class AccountController : Controller
    {
        // ⭐️ CAMBIO 1: Usar el servicio centralizado, no HttpClient directo.
        private readonly IAuthService _authService;

        // ⭐️ CAMBIO 2: Inyectar el servicio centralizado (DI)
        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        // GET: Muestra la vista de login de Administrador
        public IActionResult Index()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var request = new LoginRequest { Email = model.Email, Password = model.Password };

            try
            {
                // ⭐️ CAMBIO 3: Llamada al servicio centralizado para la autenticación
                string tokenResponse = await _authService.LoginAsync(request);

                // 🔑 Aquí deserializarías, guardarías el token de Admin y establecerías la sesión

                TempData["Success"] = $"ADMIN LOGUEADO. Respuesta: {tokenResponse.Substring(0, 50)}...";

                // ⭐️ REDIRECCIÓN DE ADMIN: Ir al Dashboard de Admin (sin parámetro 'area')
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Login fallido. {ex.Message}");
                return View(model);
            }
        }

        //[HttpPost]
        //public async Task<IActionResult> Index(LoginViewModel model)
        //{
        //    Console.WriteLine("**** DEBUG REAL ****");
        //    Console.WriteLine($"Username: {model.Username}");
        //    Console.WriteLine($"Password: {model.Password}");

        //    var body = new
        //    {
        //        username = model.Username,
        //        password = model.Password
        //    };

        //    string json = JsonSerializer.Serialize(body);
        //    Console.WriteLine("JSON enviado:");
        //    Console.WriteLine(json);

        //    // 🚀 Aquí enviamos el request manual
        //    var req = new HttpRequestMessage(HttpMethod.Post,
        //        "https://dummyjson.com/auth/login");

        //    req.Content = new StringContent(json, Encoding.UTF8, "application/json");
        //    req.Headers.Add("Accept", "application/json");

        //    var res = await _http.SendAsync(req);
        //    var resBody = await res.Content.ReadAsStringAsync();

        //    Console.WriteLine("API respondió:");
        //    Console.WriteLine(resBody);

        //    if (res.IsSuccessStatusCode)
        //    {
        //        TempData["Success"] = "LOGIN OK!";
        //        return RedirectToAction("Dashboard");
        //    }

        //    ModelState.AddModelError("", $"Credenciales incorrectas. API dice: {resBody}");
        //    return View(model);
        //}

        public IActionResult Dashboard()
        {
            return View();
        }

    }
}

