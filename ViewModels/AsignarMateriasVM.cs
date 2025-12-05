using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC19_9.ViewModels
{
    public class AsignarMateriasVM
    {
        [Required]
        public int AlumnoId { get; set; }

        public string? AlumnoNombre { get; set; }

        // Materias seleccionadas en el multiselect
        public List<int> MateriasSeleccionadas { get; set; } = new();

        // Opciones para el multiselect
        public List<SelectListItem> MateriasOpciones { get; set; } = new();

        [Display(Name = "Año Lectivo")]
        public int AnioLectivo { get; set; } = DateTime.Now.Year;

        [Display(Name = "Fecha de Inscripción")]
        [DataType(DataType.Date)]
        public DateTime FechaInscripcion { get; set; } = DateTime.Today;
    }
}
