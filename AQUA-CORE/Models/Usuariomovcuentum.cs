using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Usuariomovcuentum
{
    public int IdusuMed { get; set; }

    public int? Idusuario { get; set; }

    public int? Cuenta { get; set; }

    public string? TipoMov { get; set; }

    public DateOnly FechaMov { get; set; }

    public string Motivo { get; set; } = null!;

    public int Iduser { get; set; }
}
