using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC19_9.Models
{
    public class Cursada
    {
        public int Id { get; set; }

        [Display(Name = "Alumno")]
        public int AlumnoId { get; set; }
        public Alumno Alumno { get; set; } = null!;

        [Display(Name = "Materia")]
        public int MateriaId { get; set; }
        public Materia Materia { get; set; } = null!;

        [Display(Name = "Año Lectivo")]
        public int AnioLectivo { get; set; }

        [Display(Name = "Fecha de Inscripción")]
        [DataType(DataType.Date)]
        public DateTime FechaInscripcion { get; set; } = DateTime.Today;

        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
    }
}
