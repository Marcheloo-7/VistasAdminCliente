using Front_Admin.Models;

namespace Front_Admin.Services
{
    public interface IAuthService
    {
        // El método lanza una excepción si el login falla (401, 500, etc.). 
        // Si es exitoso, devuelve el cuerpo JSON de la respuesta (incluyendo el token).
        Task<string> LoginAsync(LoginRequest request);
    }
}
