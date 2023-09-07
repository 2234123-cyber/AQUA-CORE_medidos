using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTiporelacion
{
    public int IdtipoRelacion { get; set; }

    public string? ClaveTipoRelacion { get; set; }

    public string Descripcion { get; set; } = null!;
}
