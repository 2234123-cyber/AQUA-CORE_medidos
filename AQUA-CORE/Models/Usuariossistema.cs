using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Usuariossistema
{
    public int UserId { get; set; }

    public int RolId { get; set; }

    public int EstadoUsuarioId { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string UsuarioSistema { get; set; } = null!;

    public string PasswordU { get; set; } = null!;

    public string? Email { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual Estadosusuario EstadoUsuario { get; set; } = null!;

    public virtual Role Rol { get; set; } = null!;
}
