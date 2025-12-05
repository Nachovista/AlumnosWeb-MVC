using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC19_9.ViewModels
{
    public class ResetPasswordVM
    {
        [Required]
        public string UserId { get; set; } = null!;
        public string? Email { get; set; }
        public string? NombreCompleto { get; set; }

        [Required, DataType(DataType.Password), MinLength(6)]
        public string NewPassword { get; set; } = null!;

        [DataType(DataType.Password), Compare(nameof(NewPassword), ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
