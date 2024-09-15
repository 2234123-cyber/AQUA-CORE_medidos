
using AQUA_CORE.Models.Administracion;
using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;



    namespace AQUA_CORE
{
        public class ApplicationDbContext : IdentityDbContext<UsuarioCore>
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }
        }

   

}


