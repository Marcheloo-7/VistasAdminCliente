namespace Front_Admin.Models
{
    public class LoginRequest
    {
        // Usamos mayúsculas iniciales, siguiendo la convención de C#
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
