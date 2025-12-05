using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC19_9.Models
{
    public class Alumno
    {
        public int Id { get; set; }

        [Required, MaxLength(60)]
        public string Nombre { get; set; } = null!;

        [Required, MaxLength(60)]
        public string Apellido { get; set; } = null!;

        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public ICollection<Cursada> Cursadas { get; set; } = new List<Cursada>();
    }
}