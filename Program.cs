using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PruebaEvaluacion02.Data;

var builder = WebApplication.CreateBuilder(args);

// 🔹 1. Configurar cadena de conexión (SQLite)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? "Data Source=PruebaEvaluacion02.db";

// 🔹 2. Registrar ApplicationDbContext con SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// 🔹 3. Configurar Identity con EntityFramework
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// 🔹 4. Habilitar controladores con vistas
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ===================================================
// 🔹 Pipeline de la aplicación
// ===================================================
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // 👈 en lugar de MapStaticAssets()

app.UseRouting();

app.UseAuthentication(); // 👈 necesario antes de Authorization
app.UseAuthorization();

// 🔹 Rutas MVC por defecto
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 🔹 Rutas de Razor Pages (para Identity: login, register, etc.)
app.MapRazorPages();

app.Run();
