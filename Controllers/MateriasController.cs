using CodeFirstMVC19_9.Data;
using CodeFirstMVC19_9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstMVC19_9.Controllers
{
    [Authorize]
    public class MateriasController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public MateriasController(ApplicationDbContext ctx) => _ctx = ctx;

        [Authorize(Roles = "Admin,Profe,Alumno")]
        public async Task<IActionResult> Index() =>
            View(await _ctx.Materias.AsNoTracking().ToListAsync());

        [Authorize(Roles = "Admin,Profe,Alumno")]
        public async Task<IActionResult> Details(int id)
        {
            var m = await _ctx.Materias.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return m == null ? NotFound() : View(m);
        }

        [Authorize(Policy = "CanWrite")]
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Create(Materia m)
        {
            if (!ModelState.IsValid) return View(m);
            _ctx.Add(m); await _ctx.SaveChangesAsync();
            TempData["ok"] = "Materia creada";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Edit(int id)
        {
            var m = await _ctx.Materias.FindAsync(id);
            return m == null ? NotFound() : View(m);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Edit(int id, Materia m)
        {
            if (id != m.Id) return BadRequest();
            if (!ModelState.IsValid) return View(m);
            _ctx.Update(m); await _ctx.SaveChangesAsync();
            TempData["ok"] = "Materia actualizada";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Delete(int id)
        {
            var m = await _ctx.Materias.FindAsync(id);
            return m == null ? NotFound() : View(m);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var m = await _ctx.Materias.FindAsync(id);
            if (m != null) { _ctx.Remove(m); await _ctx.SaveChangesAsync(); }
            TempData["ok"] = "Materia eliminada";
            return RedirectToAction(nameof(Index));
        }
    }
}
