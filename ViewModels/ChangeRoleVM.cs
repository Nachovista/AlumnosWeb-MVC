using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CodeFirstMVC19_9.ViewModels
{
    public class ChangeRoleVM
    {
        [Required]
        public string UserId { get; set; } = null!;
        public string? Email { get; set; }
        public string? NombreCompleto { get; set; }

        public IList<string> RolesActuales { get; set; } = new List<string>();

        [Required, Display(Name = "Nuevo rol")]
        public string RolSeleccionado { get; set; } = null!;

        public IEnumerable<SelectListItem> RolesDisponibles { get; set; } = new List<SelectListItem>();
    }
}
