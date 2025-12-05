using CodeFirstMVC19_9.Data;
using CodeFirstMVC19_9.Models;
using CodeFirstMVC19_9.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstMVC19_9.Controllers
{
    [Authorize(Policy = "CanWrite")] // Solo Admin/Profe
    public class AlumnosMateriasController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public AlumnosMateriasController(ApplicationDbContext ctx) => _ctx = ctx;

        // GET: /AlumnosMaterias/Assign/5
        public async Task<IActionResult> Assign(int alumnoId, int? anio)
        {
            var alumno = await _ctx.Alumnos.AsNoTracking().FirstOrDefaultAsync(a => a.Id == alumnoId);
            if (alumno == null) return NotFound();

            var year = anio ?? DateTime.Now.Year;

            var materias = await _ctx.Materias
                .OrderBy(m => m.Nombre)
                .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Nombre })
                .ToListAsync();

            // Cursadas actuales del alumno en ese año (para preseleccionar)
            var actuales = await _ctx.Cursadas
                .Where(c => c.AlumnoId == alumnoId && c.AnioLectivo == year)
                .Select(c => c.MateriaId)
                .ToListAsync();

            var vm = new AsignarMateriasVM
            {
                AlumnoId = alumno.Id,
                AlumnoNombre = $"{alumno.Apellido}, {alumno.Nombre}",
                MateriasOpciones = materias,
                MateriasSeleccionadas = actuales,
                AnioLectivo = year,
                FechaInscripcion = DateTime.Today
            };

            return View(vm);
        }

        // POST: /AlumnosMaterias/Assign
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(AsignarMateriasVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.MateriasOpciones = await _ctx.Materias
                    .OrderBy(m => m.Nombre)
                    .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Nombre })
                    .ToListAsync();
                return View(vm);
            }

            // Materias que YA tiene el alumno este año
            var actuales = await _ctx.Cursadas
                .Where(c => c.AlumnoId == vm.AlumnoId && c.AnioLectivo == vm.AnioLectivo)
                .ToListAsync();

            var actualesSet = actuales.Select(c => c.MateriaId).ToHashSet();
            var nuevasSet = vm.MateriasSeleccionadas.Distinct().ToHashSet();

            // Agregar las que no están
            foreach (var add in nuevasSet.Except(actualesSet))
            {
                _ctx.Cursadas.Add(new Cursada
                {
                    AlumnoId = vm.AlumnoId,
                    MateriaId = add,
                    AnioLectivo = vm.AnioLectivo,
                    FechaInscripcion = vm.FechaInscripcion
                });
            }

            // Quitar las que ya no están seleccionadas
            foreach (var del in actuales.Where(c => !nuevasSet.Contains(c.MateriaId)))
            {
                _ctx.Cursadas.Remove(del);
            }

            await _ctx.SaveChangesAsync();
            TempData["ok"] = "Materias del alumno actualizadas.";
            return RedirectToAction("Details", "Alumnos", new { id = vm.AlumnoId });
        }
    }
}
