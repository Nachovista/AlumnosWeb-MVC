using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC19_9.Models
{
    public class Nota
    {
        public int Id { get; set; }

        [Range(0, 10)]
        public decimal Valor { get; set; }

        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Today;

        public int CursadaId { get; set; }
        public Cursada Cursada { get; set; } = null!;
    }
}