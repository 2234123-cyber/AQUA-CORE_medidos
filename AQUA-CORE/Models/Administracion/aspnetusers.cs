using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class aspnetusers
    {
        [Display(Name = "ID de usuario")]
        public string Id { get; set; }

        [Display(Name = "Nombre de usuario")]
        [Required]
        [StringLength(256)]
        public string UserName { get; set; }

        [Display(Name = "Usuario normalizado")]
        [StringLength(256)]
        public string NormalizedUserName { get; set; }

        [Display(Name = "Email")]
        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; }

        [Display(Name = "Email normalizado")]
        [StringLength(256)]
        public string NormalizedEmail { get; set; }

        [Display(Name = "Email confirmado")]
        public bool EmailConfirmed { get; set; }

        [Display(Name = "Password Hash")]
        public string PasswordHash { get; set; }

        [Display(Name = "Security Stamp")]
        public string SecurityStamp { get; set; }

        [Display(Name = "Concurrency Stamp")]
        public string ConcurrencyStamp { get; set; }

        [Display(Name = "Número de teléfono")]
        [Phone]
        public string PhoneNumber { get; set; }

        [Display(Name = "Número de teléfono confirmado")]
        public bool PhoneNumberConfirmed { get; set; }

        [Display(Name = "Habilitar autenticación de dos factores")]
        public bool TwoFactorEnabled { get; set; }

        [Display(Name = "Fin del bloqueo")]
        public DateTimeOffset? LockoutEnd { get; set; }

        [Display(Name = "Habilitar bloqueo")]
        public bool LockoutEnabled { get; set; }

        [Display(Name = "Conteo de intentos fallidos")]
        public int AccessFailedCount { get; set; }

        [Display(Name = "ID Departamento")]
        public int? IDDepartamento { get; set; }

        [Display(Name = "ID Proveedor")]
        public int? IDProveedor { get; set; }

        [Display(Name = "Cuenta")]
        public int? Cuenta { get; set; }

        [Display(Name = "ID Comunidad")]
        public int? IDComunidad { get; set; }

        [Display(Name = "Nombre Completo")]
        [StringLength(256)]
        public string NombreCompleto { get; set; }
    }
}
