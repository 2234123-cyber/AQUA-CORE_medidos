using AQUA_CORE.Models;
using AQUA_CORE.Servicios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Se copia una línea igual a está pero reemplazando el parametro de la interfaz y el nombre de la clase que contiene los métodos
builder.Services.AddTransient<IRepositorioRegion, RepositorioRegion>();
builder.Services.AddTransient<IRepositorioAlgoritmos, RepositorioAlgoritmo>();
<<<<<<< HEAD
builder.Services.AddTransient<IRepositorioSectores, RepositorioSectores>();
=======
builder.Services.AddTransient<IRepositorioRutas, RepositorioRutas>();
<<<<<<< HEAD
builder.Services.AddTransient<IRepositorioSituacion, RepositorioSituacion>();
=======
>>>>>>> eb858b937dceb2225e8248dabb85175dfad85fc3
>>>>>>> d407289af72de77bfb18941440b408ed51750c7b

builder.Services.AddDbContext<DbA8c8a1Aquan6Context>(optionsBuilder => optionsBuilder.UseMySql(builder.Configuration.GetConnectionString("ConexionMySql"), Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.26-mysql")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


 IWebHostEnvironment env = app.Environment;
Rotativa.AspNetCore.RotativaConfiguration.Setup(env.WebRootPath, "../Rotativa/Windows");
app.Run();
