using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CBanco
{
    public int Idbanco { get; set; }

    public string ClaveBanco { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? RazonSocial { get; set; }

    public string? Rfc { get; set; }
}
