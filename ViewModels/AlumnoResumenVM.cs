using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC19_9.ViewModels
{
    public class AlumnoResumenVM
    {
        public int AlumnoId { get; set; }
        public string NombreCompleto { get; set; } = "";
        public string? Email { get; set; }

        [Display(Name = "Materias activas (año actual)")]
        public int CantMateriasActivas { get; set; }
        public List<string> MateriasActivas { get; set; } = new();

        [Display(Name = "Promedio general")]
        public decimal? PromedioGeneral { get; set; }

        public List<NotaItem> UltimasNotas { get; set; } = new();

        public int AnioLectivo { get; set; }
        public class NotaItem
        {
            public DateTime Fecha { get; set; }
            public decimal Valor { get; set; }
            public string Materia { get; set; } = "";
        }
    }
}
