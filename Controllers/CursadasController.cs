using CodeFirstMVC19_9.Data;
using CodeFirstMVC19_9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstMVC19_9.Controllers
{
    [Authorize]
    public class CursadasController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public CursadasController(ApplicationDbContext ctx) => _ctx = ctx;

        [Authorize(Roles = "Admin,Profe,Alumno")]
        public async Task<IActionResult> Index()
        {
            var data = await _ctx.Cursadas
                .Include(c => c.Alumno)
                .Include(c => c.Materia)
                .AsNoTracking()
                .ToListAsync();
            return View(data);
        }

        [Authorize(Roles = "Admin,Profe,Alumno")]
        public async Task<IActionResult> Details(int id)
        {
            var c = await _ctx.Cursadas
                .Include(x => x.Alumno).Include(x => x.Materia)
                .Include(x => x.Notas)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            return c == null ? NotFound() : View(c);
        }

        [Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Create()
        {
            await LoadCombos();
            return View(new Cursada { FechaInscripcion = DateTime.Today, AnioLectivo = DateTime.Now.Year });
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Create(Cursada m)
        {
            if (!ModelState.IsValid) { await LoadCombos(); return View(m); }
            _ctx.Add(m); await _ctx.SaveChangesAsync();
            TempData["ok"] = "Cursada creada";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Edit(int id)
        {
            var c = await _ctx.Cursadas.FindAsync(id);
            if (c == null) return NotFound();
            await LoadCombos();
            return View(c);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Edit(int id, Cursada m)
        {
            if (id != m.Id) return BadRequest();
            if (!ModelState.IsValid) { await LoadCombos(); return View(m); }
            _ctx.Update(m); await _ctx.SaveChangesAsync();
            TempData["ok"] = "Cursada actualizada";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Delete(int id)
        {
            var c = await _ctx.Cursadas
                .Include(x => x.Alumno).Include(x => x.Materia)
                .FirstOrDefaultAsync(x => x.Id == id);
            return c == null ? NotFound() : View(c);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var c = await _ctx.Cursadas.FindAsync(id);
            if (c != null) { _ctx.Cursadas.Remove(c); await _ctx.SaveChangesAsync(); }
            TempData["ok"] = "Cursada eliminada";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCombos()
        {
            ViewBag.AlumnoId = new SelectList(
                await _ctx.Alumnos.OrderBy(a => a.Apellido).ThenBy(a => a.Nombre).ToListAsync(),
                "Id", "Apellido");
            ViewBag.MateriaId = new SelectList(
                await _ctx.Materias.OrderBy(m => m.Nombre).ToListAsync(),
                "Id", "Nombre");
        }
    }
}
