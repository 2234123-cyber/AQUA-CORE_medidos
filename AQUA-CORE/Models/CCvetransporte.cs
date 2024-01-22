using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CCvetransporte
{
    public int Idcve { get; set; }

    public string? Clave { get; set; }

    public string Descripcion { get; set; } = null!;

    public DateTime? Fivigencia { get; set; }

    public DateTime? Ffvigencia { get; set; }

    public string Version { get; set; } = null!;

    public int Revision { get; set; }

    public DateTime? Fpublicacion { get; set; }
}
