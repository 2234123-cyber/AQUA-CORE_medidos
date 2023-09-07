using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CLocalidad
{
    public int Idlocalidad { get; set; }

    public string? CLocalidad1 { get; set; }

    public string CEstado { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
