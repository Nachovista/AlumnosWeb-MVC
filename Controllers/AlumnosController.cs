using CodeFirstMVC19_9.Data;
using CodeFirstMVC19_9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstMVC19_9.Controllers
{
    [Authorize]
    public class AlumnosController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public AlumnosController(ApplicationDbContext ctx) => _ctx = ctx;

        [Authorize(Roles = "Admin,Profe,Alumno")]
        public async Task<IActionResult> Index()
        {
            var data = await _ctx.Alumnos.AsNoTracking().ToListAsync();
            return View(data);
        }

        [Authorize(Roles = "Admin,Profe,Alumno")]
        public async Task<IActionResult> Details(int id)
        {
            var a = await _ctx.Alumnos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return a == null ? NotFound() : View(a);
        }



        [Authorize(Policy = "CanWrite")]
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Create(Alumno m)
        {
            if (!ModelState.IsValid) return View(m);
            _ctx.Add(m); await _ctx.SaveChangesAsync();
            TempData["ok"] = "Alumno creado";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Edit(int id)
        {
            var a = await _ctx.Alumnos.FindAsync(id);
            return a == null ? NotFound() : View(a);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Edit(int id, Alumno m)
        {
            if (id != m.Id) return BadRequest();
            if (!ModelState.IsValid) return View(m);
            _ctx.Update(m); await _ctx.SaveChangesAsync();
            TempData["ok"] = "Alumno actualizado";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Delete(int id)
        {
            var a = await _ctx.Alumnos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return a == null ? NotFound() : View(a);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var a = await _ctx.Alumnos.FindAsync(id);
            if (a != null) { _ctx.Remove(a); await _ctx.SaveChangesAsync(); }
            TempData["ok"] = "Alumno eliminado";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Profe,Alumno")]
        public async Task<IActionResult> Resumen(int id)
        {
            var alumno = await _ctx.Alumnos.FindAsync(id);
            if (alumno is null) return NotFound();

            int year = DateTime.Now.Year;

            // Materias activas del año actual
            var materiasActivas = await _ctx.Cursadas
                .Where(c => c.AlumnoId == id && c.AnioLectivo == year)
                .Select(c => c.Materia.Nombre)
                .Distinct()
                .OrderBy(n => n)
                .ToListAsync();

            // Todas las notas del alumno (cualquier año) para promedio general
            var notasQuery = from n in _ctx.Notas
                             join c in _ctx.Cursadas on n.CursadaId equals c.Id
                             where c.AlumnoId == id
                             select n.Valor;

            decimal? promedio = null;
            if (await notasQuery.AnyAsync())
                promedio = Math.Round(await notasQuery.AverageAsync(), 2);

            // Últimas 5 notas (con materia)
            var ultimasNotas = await (from n in _ctx.Notas
                                      join c in _ctx.Cursadas on n.CursadaId equals c.Id
                                      join m in _ctx.Materias on c.MateriaId equals m.Id
                                      where c.AlumnoId == id
                                      orderby n.Fecha descending
                                      select new ViewModels.AlumnoResumenVM.NotaItem
                                      {
                                          Fecha = n.Fecha,
                                          Valor = n.Valor,
                                          Materia = m.Nombre
                                      })
                                      .Take(5)
                                      .ToListAsync();

            var vm = new CodeFirstMVC19_9.ViewModels.AlumnoResumenVM
            {
                AlumnoId = alumno.Id,
                NombreCompleto = $"{alumno.Apellido}, {alumno.Nombre}",
                Email = alumno.Email,
                CantMateriasActivas = materiasActivas.Count,
                MateriasActivas = materiasActivas,
                PromedioGeneral = promedio,
                UltimasNotas = ultimasNotas,
                AnioLectivo = year
            };

            return View(vm);
        }


    }
}
