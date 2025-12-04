using System.Text.Json;
using System.Text;
using Front_Admin.Models;

namespace Front_Admin.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        
        private const string ApiUrl = "https://apienterprice-cyeda5bcabgwfzep.canadacentral-01.azurewebsites.net/api/ApiAuth/Login";

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> LoginAsync(LoginRequest request)
        {
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            string json = JsonSerializer.Serialize(request, jsonOptions);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(ApiUrl, content);

            var resBody = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                // Retorna el cuerpo JSON completo
                return resBody;
            }
            else
            {
                // Lanza una excepción que será atrapada por el Controller
                string errorMessage = string.IsNullOrWhiteSpace(resBody)
                    ? $"Error {response.StatusCode}: La API no devolvió cuerpo."
                    : resBody;

                throw new Exception($"Credenciales Inválidas o Error de API: {errorMessage}");
            }
        }
    }
}
