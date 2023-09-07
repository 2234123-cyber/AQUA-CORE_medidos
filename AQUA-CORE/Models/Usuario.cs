using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Usuario
{
    public int Idusuario { get; set; }

    public int Cuenta { get; set; }

    public string? Nombre { get; set; }

    public string CPais { get; set; } = null!;

    public string CEstado { get; set; } = null!;

    public int Idmunicipio { get; set; }

    public int Idlocalidad { get; set; }

    public string? Cp { get; set; }

    public int IdColonia { get; set; }

    public int Idvia { get; set; }

    public string IdCalle { get; set; } = null!;

    public string? Numext { get; set; }

    public string? Numint { get; set; }

    public string? Referencias { get; set; }

    public string? Telefono { get; set; }

    public string? Telefono2 { get; set; }

    public string? Email { get; set; }

    public string Password { get; set; } = null!;

    public string? Pregsect { get; set; }

    public string? Ressect { get; set; }

    public int Iduser { get; set; }

    public string ClaveTipoUsuario { get; set; } = null!;

    public int? Numlec { get; set; }
}
