using AQUA_CORE.Models.Administracion;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace AQUA_CORE
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, UserManager<UsuarioCore> userManager)
        {
            //var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            //string[] roleNames = { "Admin", "User" , "Director", "Comercial", "Cajero", "Lecturista", "Tecnico", "Atencion", "Factibilidad","Usuario","Proveedor"};
            //IdentityResult roleResult;

            //foreach (var roleName in roleNames)
            //{
            //    var roleExist = await roleManager.RoleExistsAsync(roleName);
            //    if (!roleExist)
            //    {
            //        roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
            //    }
            //}

            //var user = await userManager.FindByEmailAsync("default@certificadodeautenticidad.com");

            //if (user == null)
            //{
            //    user = new UsuarioCore()
            //    {
            //        UserName = "default",
            //        Email = "soporte@vigmaconsultores.com",
            //        NombreCompleto= "default"

            //    };
            //    await userManager.CreateAsync(user, "Vigma@2024*");
            //}
            //await userManager.AddToRoleAsync(user, "User");

            //var user2 = await userManager.FindByEmailAsync("webmaster@vigmaconsultores.com");

            //if (user2 == null)
            //{
            //    user2 = new UsuarioCore()
            //    {
            //        UserName = "Admin",
            //        Email = "webmaster@vigmaconsultores.com",
            //        NombreCompleto ="ISRAEL VILLAR MEDINA"
            //    };
            //    await userManager.CreateAsync(user2, "Vigma@2024*");
            //}
            //await userManager.AddToRoleAsync(user2, "Admin");
        }
    }
}


