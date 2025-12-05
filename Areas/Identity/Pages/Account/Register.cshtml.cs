using System.ComponentModel.DataAnnotations;
using CodeFirstMVC19_9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;

namespace CodeFirstMVC19_9.Areas.Identity.Pages.Account
{
    [Authorize(Roles = "Admin")] // solo Admin
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<RegisterModel> _logger;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        [BindProperty] public InputModel Input { get; set; } = new();
        public IEnumerable<SelectListItem> Roles { get; set; } = Enumerable.Empty<SelectListItem>();
        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required, EmailAddress]
            public string Email { get; set; } = null!;

            [Required, DataType(DataType.Password), MinLength(6)]
            public string Password { get; set; } = null!;

            [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
            public string ConfirmPassword { get; set; } = null!;

            [Display(Name = "Nombre completo"), MaxLength(100)]
            public string? NombreCompleto { get; set; }

            [Required, Display(Name = "Rol")]
            public string RolSeleccionado { get; set; } = null!;
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
            Roles = _roleManager.Roles
                .Select(r => new SelectListItem { Value = r.Name!, Text = r.Name! })
                .OrderBy(x => x.Text)
                .ToList();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            Roles = _roleManager.Roles
                .Select(r => new SelectListItem { Value = r.Name!, Text = r.Name! })
                .OrderBy(x => x.Text)
                .ToList();

            if (!ModelState.IsValid) return Page();

            if (!await _roleManager.RoleExistsAsync(Input.RolSeleccionado))
            {
                ModelState.AddModelError(nameof(Input.RolSeleccionado), "Rol inválido.");
                return Page();
            }

            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                EmailConfirmed = true,
                NombreCompleto = Input.NombreCompleto
            };

            var result = await _userManager.CreateAsync(user, Input.Password);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
                return Page();
            }

            await _userManager.AddToRoleAsync(user, Input.RolSeleccionado);
            _logger.LogInformation("Usuario {Email} creado con rol {Rol}.", Input.Email, Input.RolSeleccionado);
            TempData["ok"] = $"Usuario {Input.Email} creado con rol {Input.RolSeleccionado}.";

            // el Admin permanece logueado
            return LocalRedirect(returnUrl);
        }
    }
}
