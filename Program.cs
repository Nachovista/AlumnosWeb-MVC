using CodeFirstMVC19_9.Data;
using CodeFirstMVC19_9.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- SOLO EN DESARROLLO: claves efímeras (cookies previos quedan inválidos al reiniciar) ---
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDataProtection()
        .UseEphemeralDataProtectionProvider(); // <- clave en memoria, se pierde al reiniciar
}

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity con ApplicationUser
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(opt =>
{
    opt.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.Configure<SecurityStampValidatorOptions>(o =>
{
    o.ValidationInterval = TimeSpan.FromMinutes(5);
});

// Cookies (rutas del área Identity)
builder.Services.ConfigureApplicationCookie(options =>
{
    // Rutas del área Identity
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";

    // Seguridad de sesión
    options.ExpireTimeSpan = TimeSpan.FromMinutes(15); // sesión expira a los 15 min de inactividad
    options.SlidingExpiration = false;                 // NO extiende la vida del cookie automáticamente
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.IsEssential = true; // evita consent issues
});


// Autorización (todas las policies en un solo bloque)
builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("CanWrite", p => p.RequireRole("Admin", "Profe"));
    opt.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
});

// MVC + Razor Pages (con convención para proteger Register)
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(options =>
{
    // Sólo Admin puede acceder a /Identity/Account/Register
    options.Conventions.AuthorizeAreaPage("Identity", "/Account/Register", "AdminOnly");
});

var app = builder.Build();

// Migrar y seedear
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    await SeedData.Run(scope.ServiceProvider);
}

// Pipeline
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Rutas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
