using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CodeFirstMVC19_9.Models;

namespace CodeFirstMVC19_9.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Alumno> Alumnos => Set<Alumno>();
        public DbSet<Materia> Materias => Set<Materia>();
        public DbSet<Cursada> Cursadas => Set<Cursada>();
        public DbSet<Nota> Notas => Set<Nota>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // Cursada -> Alumno (N..1)
            b.Entity<Cursada>()
             .HasOne(c => c.Alumno)
             .WithMany(a => a.Cursadas)
             .HasForeignKey(c => c.AlumnoId)
             .OnDelete(DeleteBehavior.Restrict);

            // Cursada -> Materia (N..1)
            b.Entity<Cursada>()
             .HasOne(c => c.Materia)
             .WithMany(m => m.Cursadas)
             .HasForeignKey(c => c.MateriaId)
             .OnDelete(DeleteBehavior.Restrict);

            // Nota -> Cursada (N..1)
            b.Entity<Nota>()
             .HasOne(n => n.Cursada)
             .WithMany(c => c.Notas)
             .HasForeignKey(n => n.CursadaId)
             .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
