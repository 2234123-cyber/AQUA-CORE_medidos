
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

        public object ComposicionColonias { get; internal set; }
        public object Parquevehicular { get; internal set; }
        public object Estados { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Mapear los nombres de las tablas de Identity a minúsculas
            modelBuilder.Entity<IdentityRole>(entity => { entity.ToTable("aspnetroles"); });
            modelBuilder.Entity<IdentityUserRole<string>>(entity => { entity.ToTable("aspnetuserroles"); });
            modelBuilder.Entity<UsuarioCore>(entity => { entity.ToTable("aspnetusers"); });
            modelBuilder.Entity<IdentityUserClaim<string>>(entity => { entity.ToTable("aspnetuserclaims"); });
            modelBuilder.Entity<IdentityUserLogin<string>>(entity => { entity.ToTable("aspnetuserlogins"); });
            modelBuilder.Entity<IdentityRoleClaim<string>>(entity => { entity.ToTable("aspnetroleclaims"); });
            modelBuilder.Entity<IdentityUserToken<string>>(entity => { entity.ToTable("aspnetusertokens"); });
        }
    }

   

}


