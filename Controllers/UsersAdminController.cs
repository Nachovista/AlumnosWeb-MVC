using CodeFirstMVC19_9.Models;
using CodeFirstMVC19_9.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirstMVC19_9.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersAdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userMgr;
        private readonly RoleManager<IdentityRole> _roleMgr;

        public UsersAdminController(UserManager<ApplicationUser> userMgr, RoleManager<IdentityRole> roleMgr)
        {
            _userMgr = userMgr;
            _roleMgr = roleMgr;
        }

        // GET: /UsersAdmin
        public async Task<IActionResult> Index()
        {
            var users = _userMgr.Users.ToList();
            var result = new List<(ApplicationUser user, IList<string> roles)>();

            foreach (var u in users)
            {
                var roles = await _userMgr.GetRolesAsync(u);
                result.Add((u, roles));
            }

            return View(result);
        }

        // GET: /UsersAdmin/ChangeRole/{id}
        public async Task<IActionResult> ChangeRole(string id)
        {
            var user = await _userMgr.FindByIdAsync(id);
            if (user == null) return NotFound();

            var rolesActuales = await _userMgr.GetRolesAsync(user);

            var vm = new ChangeRoleVM
            {
                UserId = user.Id,
                Email = user.Email,
                NombreCompleto = user.NombreCompleto,
                RolesActuales = rolesActuales,
                RolesDisponibles = _roleMgr.Roles.Select(r => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = r.Name!,
                    Text = r.Name!
                }).ToList()
            };
            return View(vm);
        }

        // POST: /UsersAdmin/ChangeRole
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(ChangeRoleVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.RolesDisponibles = _roleMgr.Roles.Select(r => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                { Value = r.Name!, Text = r.Name! }).ToList();
                return View(vm);
            }

            var user = await _userMgr.FindByIdAsync(vm.UserId);
            if (user == null) return NotFound();

            if (!await _roleMgr.RoleExistsAsync(vm.RolSeleccionado))
            {
                ModelState.AddModelError(nameof(vm.RolSeleccionado), "Rol inválido.");
                vm.RolesDisponibles = _roleMgr.Roles.Select(r => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                { Value = r.Name!, Text = r.Name! }).ToList();
                return View(vm);
            }

            // Para simplificar: dejamos UN solo rol activo (el elegido)
            var rolesActuales = await _userMgr.GetRolesAsync(user);
            await _userMgr.RemoveFromRolesAsync(user, rolesActuales);
            await _userMgr.AddToRoleAsync(user, vm.RolSeleccionado);

            TempData["ok"] = $"Rol actualizado a {vm.RolSeleccionado} para {user.Email}.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /UsersAdmin/ResetPassword/{id}
        public async Task<IActionResult> ResetPassword(string id)
        {
            var user = await _userMgr.FindByIdAsync(id);
            if (user == null) return NotFound();

            var vm = new ResetPasswordVM
            {
                UserId = user.Id,
                Email = user.Email,
                NombreCompleto = user.NombreCompleto
            };
            return View(vm);
        }

        // POST: /UsersAdmin/ResetPassword
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _userMgr.FindByIdAsync(vm.UserId);
            if (user == null) return NotFound();

            var token = await _userMgr.GeneratePasswordResetTokenAsync(user);
            var res = await _userMgr.ResetPasswordAsync(user, token, vm.NewPassword);
            if (!res.Succeeded)
            {
                foreach (var e in res.Errors) ModelState.AddModelError("", e.Description);
                return View(vm);
            }

            TempData["ok"] = $"Contraseña reseteada para {user.Email}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
