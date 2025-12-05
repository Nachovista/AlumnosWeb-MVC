using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC19_9.Models
{
    public class Materia
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = null!;

        [MaxLength(300)]
        public string? Descripcion { get; set; }

        public ICollection<Cursada> Cursadas { get; set; } = new List<Cursada>();
    }
}