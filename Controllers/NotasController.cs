using CodeFirstMVC19_9.Data;
using CodeFirstMVC19_9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstMVC19_9.Controllers
{
    [Authorize]
    public class NotasController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public NotasController(ApplicationDbContext ctx) => _ctx = ctx;

        // crear nota para una cursada
        [Authorize(Policy = "CanWrite")]
        public IActionResult Create(int cursadaId) => View(new Nota { CursadaId = cursadaId });

        [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Create(Nota m)
        {
            if (!ModelState.IsValid) return View(m);
            _ctx.Add(m); await _ctx.SaveChangesAsync();
            TempData["ok"] = "Nota cargada";
            return RedirectToAction("Details", "Cursadas", new { id = m.CursadaId });
        }

        [Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Edit(int id)
        {
            var n = await _ctx.Notas.FindAsync(id);
            return n == null ? NotFound() : View(n);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Edit(int id, Nota m)
        {
            if (id != m.Id) return BadRequest();
            if (!ModelState.IsValid) return View(m);
            _ctx.Update(m); await _ctx.SaveChangesAsync();
            TempData["ok"] = "Nota actualizada";
            return RedirectToAction("Details", "Cursadas", new { id = m.CursadaId });
        }

        [Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> Delete(int id)
        {
            var n = await _ctx.Notas.Include(x => x.Cursada).FirstOrDefaultAsync(x => x.Id == id);
            return n == null ? NotFound() : View(n);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Policy = "CanWrite")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var n = await _ctx.Notas.FindAsync(id);
            if (n != null)
            {
                var curId = n.CursadaId;
                _ctx.Notas.Remove(n); await _ctx.SaveChangesAsync();
                TempData["ok"] = "Nota eliminada";
                return RedirectToAction("Details", "Cursadas", new { id = curId });
            }
            return RedirectToAction("Index", "Cursadas");
        }
    }
}
