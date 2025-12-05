using CodeFirstMVC19_9.Models;
using CodeFirstMVC19_9.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirstMVC19_9.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userMgr;
        private readonly RoleManager<IdentityRole> _roleMgr;

        public UsersController(UserManager<ApplicationUser> userMgr, RoleManager<IdentityRole> roleMgr)
        {
            _userMgr = userMgr;
            _roleMgr = roleMgr;
        }

        // GET: /Users/Create
        public IActionResult Create()
        {
            ViewBag.Roles = _roleMgr.Roles.Select(r => r.Name).ToList(); // ["Admin","Profe","Alumno"]
            return View(new CreateUserVM());
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateUserVM vm)
        {
            ViewBag.Roles = _roleMgr.Roles.Select(r => r.Name).ToList();
            if (!ModelState.IsValid) return View(vm);

            if (!await _roleMgr.RoleExistsAsync(vm.Rol))
            {
                ModelState.AddModelError(nameof(vm.Rol), "Rol inválido."); return View(vm);
            }

            if (await _userMgr.FindByEmailAsync(vm.Email) != null)
            {
                ModelState.AddModelError(nameof(vm.Email), "Ya existe un usuario con ese email.");
                return View(vm);
            }

            var user = new ApplicationUser { UserName = vm.Email, Email = vm.Email, EmailConfirmed = true, NombreCompleto = vm.NombreCompleto };
            var res = await _userMgr.CreateAsync(user, vm.Password);
            if (!res.Succeeded)
            {
                foreach (var e in res.Errors) ModelState.AddModelError("", e.Description);
                return View(vm);
            }

            await _userMgr.AddToRoleAsync(user, vm.Rol);
            TempData["ok"] = $"Usuario {vm.Email} creado con rol {vm.Rol}.";
            return RedirectToAction("Index", "Home");
        }

    }
}
