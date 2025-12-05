using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC19_9.ViewModels
{
    public class CreateUserVM
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required, MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Display(Name = "Nombre completo")]
        public string? NombreCompleto { get; set; }

        [Required]
        public string Rol { get; set; } = null!;
    }
}
