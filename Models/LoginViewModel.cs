using System.ComponentModel.DataAnnotations;

namespace Front_Admin.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo electrónico inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        //[Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        //public string Username { get; set; } = string.Empty;

        //[Required(ErrorMessage = "La contraseña es obligatoria.")]
        //public string Password { get; set; } = string.Empty;
    }
}
