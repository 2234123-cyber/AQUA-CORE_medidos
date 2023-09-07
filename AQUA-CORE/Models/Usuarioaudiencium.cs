using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Usuarioaudiencium
{
    public int IdusuFac { get; set; }

    public int Idusuario { get; set; }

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

    public string? Telefono { get; set; }
}
