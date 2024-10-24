using Microsoft.AspNetCore.Identity;

namespace AQUA_CORE.Models.Administracion
{
    public class UsuarioCore: IdentityUser
    {
        public string? NombreCompleto { get; set; }

        public int IDDepartamento { get; set; }

        public int IDProveedor { get; set; }

        public int Cuenta { get; set; }

        public int IDComunidad { get; set; }

        public bool Activo { get;set; }
    }
}
