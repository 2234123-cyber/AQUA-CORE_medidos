using System;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models
{
    public class aspnetusers
    {
        [Display(Name = "ID de usuario")]
        public int id { get; set; }

        [Display(Name = "nombre de usuario")]
        public int? userName{ get; set; }

        [Display(Name = "usuario normalisado")]
        public DateTime? NormalizedUserName { get; set; }

        [Display(Name = "Email")]
        public int? Email { get; set; }

        [Display(Name = "NormalizedEmail")]
        public int? NormalizedEmail { get; set; }

        [Display(Name = "EmailConfirmed")]
        public DateTime? EmailConfirmed { get; set; }

        [Display(Name = "PasswordHash")]
        public DateTime? PasswordHash { get; set; }

        [Display(Name = "SecurityStamp")]
        public int? SecurityStamp { get; set; }

        [Display(Name = "ConcurrencyStamp")]
        public int? ConcurrencyStamp { get; set; }


        [Display(Name = "PhoneNumber")]
        public int? PhoneNumber { get; set; }

        [Display(Name = "PhoneNumberConfirmed")]
        public int? PhoneNumberConfirmed { get; set; }

        [Display(Name = "TwoFactorEnabled")]
        public int? TwoFactorEnabled { get; set; }

        [Display(Name = "LockoutEnd")]
        public int? LockoutEnd { get; set; }

        [Display(Name = "LockoutEnabled")]
        public int? LockoutEnabled { get; set; }

        [Display(Name = "AccessFailedCount")]
        public int? AccessFailedCount { get; set; }

        [Display(Name = "IDDepartamento")]
        public int? IDDepartamento { get; set; }

        [Display(Name = "IDProveedor")]
        public int? IDProveedor { get; set; }


        [Display(Name = "IDProveedor")]
        public int? Cuenta { get; set; }


        [Display(Name = "IDComunidad")]
        public int? IDComunidad { get; set; }


        [Display(Name = "NombreCompleto")]
        public int? NombreCompleto { get; set; }

    }
}
