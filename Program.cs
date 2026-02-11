using Microsoft.EntityFrameworkCore;
using MvcProceduresEF.Data;
using MvcProceduresEF.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor.
builder.Services.AddControllersWithViews();

builder.Services.AddTransient<RepositoryEnfermos>();
builder.Services.AddTransient<RepositoryDoctores>();

string connectionString = builder.Configuration.GetConnectionString("SqlHospital");
builder.Services.AddDbContext<EnfermosContext>(options => options.UseSqlServer(connectionString));

var app = builder.Build();

// Configurar el pipeline de solicitudes HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // El valor predeterminado de HSTS es de 30 días. Es posible que desee cambiarlo para escenarios de producción, consulte https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
