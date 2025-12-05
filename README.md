# CodeFirstMVC19_9 — Proyecto MVC con Identity (ES)

Proyecto ASP.NET Core MVC con **Identity** (cuentas individuales), **Code First + Migraciones**, y un dominio académico simple (**Alumnos, Materias, Cursadas**). Incluye **roles** (Admin/Profe/Alumno), **páginas de Identity traducidas al español**, **Register solo para Admin**, y front-end con **Bootswatch, DataTables, Toastr, SweetAlert2 y Font Awesome** por CDN.

---

## ✨ Funcionalidades clave
- ✅ **Identity + Roles**: Admin, Profe, Alumno.
- ✅ **Register solo Admin**: crea usuarios con *Email, Password, NombreCompleto y Rol*.
- ✅ **Extensión de ApplicationUser** (`NombreCompleto`).
- ✅ **Modelos**: Alumno, Materia, Cursada (+ CRUD con vistas y combos).
- ✅ **Relaciones**: Alumno–Cursada–Materia (muchos-a-muchos via entidad intermedia).
- ✅ **ViewModel** para escenarios M:N.
- ✅ **Migraciones** y **semillas** (roles + usuario administrador).
- ✅ **Front**: tema Bootswatch, DataTables, Toastr, SweetAlert2, Font Awesome.
- ✅ **Políticas**: `AdminOnly`, `CanWrite (Admin|Profe)`.
- ✅ **Páginas de Identity en español** (Login, AccessDenied, Logout, ForgotPassword, ConfirmEmail, Register).

---

## 🧱 Stack
- **.NET** 7/8 + ASP.NET Core MVC  
- **Entity Framework Core** (SQL Server)  
- **Identity** con `ApplicationUser`  
- **Bootstrap/Bootswatch**, **DataTables**, **Toastr**, **SweetAlert2**, **Font Awesome**

---

## ⚙️ Requisitos
- Visual Studio 2022 o `dotnet` SDK 7/8
- SQL Server (localdb o instancia de desarrollo)
- Cuenta de GitHub (para publicar el repo)

---

## 🔧 Configuración rápida

1) **Cadena de conexión**  
   Editá `appsettings.Development.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=TU_SERVIDOR;Database=CodeFirstMVC19_9;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
     }
   }
Migrar y sembrar datos
El Program.cs ejecuta db.Database.Migrate() y SeedData.Run(...) al iniciar.

Rol seed: Admin, Profe, Alumno (y se remueve el rol “Maestro” si existe).

Usuario admin seed (editar en SeedData.cs si deseás cambiarlo), por ejemplo:

Email: admin@demo.com

Password: Admin#123

Ejecutar

Visual Studio: F5

CLI:

bash
Copiar código
dotnet restore
dotnet build
dotnet run
🔐 Seguridad de sesión
Cookie no persistente (isPersistent:false en Login).

Expira a los 20 minutos y sin sliding (SlidingExpiration=false).

En Development se usan claves efímeras de Data Protection para que un reinicio invalide cookies previos (configurado en Program.cs).

👥 Roles y permisos
Admin: CRUD completo + registro de usuarios y asignación de rol.

Profe: CRUD (según CanWrite) sobre Cursada/Alumno/Nota. No crea usuarios.

Alumno: Solo lectura (según [Authorize(Roles="Alumno")] en GETs).

El acceso a /Identity/Account/Register está restringido a Admin vía policy/convention y/o [Authorize(Roles="Admin")].

🧭 Navegación / Secciones
Alumnos, Materias, Cursadas (CRUD).

Usuarios (Admin): listado, cambiar rol, resetear password.

Identity: Login, Logout, AccessDenied, ForgotPassword, ConfirmEmail, Register (ES).

🧩 Estructura de carpetas (resumen)
pgsql
Copiar código
CodeFirstMVC19_9/
 ├─ Controllers/
 ├─ Data/
 │   └─ SeedData.cs
 ├─ Models/
 │   └─ ApplicationUser.cs
 ├─ ViewModels/
 ├─ Views/
 ├─ Areas/
 │   └─ Identity/
 │       └─ Pages/Account/  (Login, Logout, AccessDenied, Register, etc. en ES)
 ├─ wwwroot/
 ├─ appsettings*.json
 └─ Program.cs
🗃️ Migraciones EF (manual opcional)
Si preferís correr migraciones manualmente:

bash
Copiar código
dotnet ef migrations add InitialCreate
dotnet ef database update
🧪 Datos de prueba
Podés ampliar SeedData para insertar Materias, Alumnos y Cursadas de ejemplo.

El README no incluye datos sensibles; cambiá las credenciales del seed antes de publicar.

🚀 Publicación en GitHub (resumen de comandos)
bash
Copiar código
git init
git branch -M main
git add .
git commit -m "Inicial: MVC + Identity (ES), modelos, seeds, políticas y front"
git remote add origin https://github.com/TU_USUARIO/CodeFirstMVC19_9.git
git push -u origin main
📝 Licencia
Este proyecto se publica con fines educativos. Elegí una licencia (MIT recomendada) y añadila como LICENSE en la raíz.



