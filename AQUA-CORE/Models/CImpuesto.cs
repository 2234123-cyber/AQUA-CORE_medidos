using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CImpuesto
{
    public int Idimpuesto { get; set; }

    public string ClaveImpuesto { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public ulong Retencion { get; set; }

    public ulong Traslado { get; set; }

    public string? Tipo { get; set; }
}
