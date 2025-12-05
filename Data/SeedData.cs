using CodeFirstMVC19_9.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstMVC19_9.Data
{
    public static class SeedData
    {
        public static async Task Run(IServiceProvider sp)
        {
            using var scope = sp.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();


            // --- ELIMINAR ROL "Maestro" SI EXISTE ---
            var maestro = await roleMgr.FindByNameAsync("Maestro");
            if (maestro != null)
            {
                // Quitar el rol de todos los usuarios que lo tengan, por las FK de AspNetUserRoles
                var usersInMaestro = await userMgr.GetUsersInRoleAsync("Maestro");
                foreach (var u in usersInMaestro)
                    await userMgr.RemoveFromRoleAsync(u, "Maestro");

                var delRes = await roleMgr.DeleteAsync(maestro);
                if (!delRes.Succeeded)
                    throw new Exception("No se pudo eliminar el rol 'Maestro': " +
                        string.Join(", ", delRes.Errors.Select(e => e.Description)));
            }


            // 1) Roles requeridos
            string[] roles = ["Admin", "Profe", "Alumno"];
            foreach (var r in roles)
                if (!await roleMgr.RoleExistsAsync(r))
                    await roleMgr.CreateAsync(new IdentityRole(r));

            // 2) Helper para crear usuario + asignar rol (idempotente)
            static async Task<ApplicationUser> EnsureUser(
                UserManager<ApplicationUser> um, RoleManager<IdentityRole> rm,
                string email, string password, string rol, string? nombreCompleto = null)
            {
                var u = await um.FindByEmailAsync(email);
                if (u == null)
                {
                    u = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        EmailConfirmed = true,
                        NombreCompleto = nombreCompleto
                    };
                    var res = await um.CreateAsync(u, password);
                    if (!res.Succeeded)
                        throw new Exception($"No se pudo crear {email}: {string.Join(", ", res.Errors.Select(e => e.Description))}");
                }
                if (!await rm.RoleExistsAsync(rol))
                    throw new Exception($"Rol inexistente: {rol}");
                if (!await um.IsInRoleAsync(u, rol))
                    await um.AddToRoleAsync(u, rol);
                return u;
            }

            // 3) Usuarios demo (⚠️ cambia contraseñas en producción)
            await EnsureUser(userMgr, roleMgr, "admin@demo.com", "Admin#123", "Admin", "Admin Demo");
            await EnsureUser(userMgr, roleMgr, "profe@demo.com", "Profe#123", "Profe", "Profe Demo");
            await EnsureUser(userMgr, roleMgr, "alumno@demo.com", "Alumno#123", "Alumno", "Alumno Demo");

            // 4) Datos de negocio (idempotente)
            if (!await ctx.Alumnos.AnyAsync())
            {
                ctx.Alumnos.AddRange(
                    new Alumno { Nombre = "Koki", Apellido = "Argento", FechaNacimiento = new DateTime(2000, 12, 10), Email = "kokiA@gmail.com" },
                    new Alumno { Nombre = "Pepe", Apellido = "Argento", FechaNacimiento = new DateTime(2001, 1, 1), Email = "pepeargento@gmail.com" }
                );
                await ctx.SaveChangesAsync();
            }

            if (!await ctx.Materias.AnyAsync())
            {
                ctx.Materias.AddRange(
                    new Materia { Nombre = "Programación I", Descripcion = "Estructuras básicas y lógica" },
                    new Materia { Nombre = "Electrónica I", Descripcion = "Conceptos básicos de electrónica" },
                    new Materia { Nombre = "Explotación de datos", Descripcion = "Análisis y grandes volúmenes" }
                );
                await ctx.SaveChangesAsync();
            }

            if (!await ctx.Cursadas.AnyAsync())
            {
                var a1 = await ctx.Alumnos.OrderBy(x => x.Id).FirstAsync();
                var a2 = await ctx.Alumnos.OrderBy(x => x.Id).Skip(1).FirstAsync();
                var m1 = await ctx.Materias.OrderBy(x => x.Id).FirstAsync();
                var m2 = await ctx.Materias.OrderBy(x => x.Id).Skip(1).FirstAsync();

                ctx.Cursadas.AddRange(
                    new Cursada { AlumnoId = a1.Id, MateriaId = m1.Id, AnioLectivo = DateTime.Now.Year, FechaInscripcion = DateTime.Today.AddDays(-30) },
                    new Cursada { AlumnoId = a2.Id, MateriaId = m2.Id, AnioLectivo = DateTime.Now.Year, FechaInscripcion = DateTime.Today.AddDays(-15) }
                );
                await ctx.SaveChangesAsync();
            }

            if (!await ctx.Notas.AnyAsync())
            {
                var c1 = await ctx.Cursadas.FirstAsync();
                ctx.Notas.AddRange(
                    new Nota { CursadaId = c1.Id, Valor = 8, Fecha = DateTime.Today.AddDays(-7) },
                    new Nota { CursadaId = c1.Id, Valor = 9, Fecha = DateTime.Today }
                );
                await ctx.SaveChangesAsync();
            }
        }
    }
}
