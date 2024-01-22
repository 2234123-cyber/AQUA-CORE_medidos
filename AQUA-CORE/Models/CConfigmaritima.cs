using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CConfigmaritima
{
    public int Idcmaritima { get; set; }

    public string? Clave { get; set; } = null!;

    public string? Descripcion { get; set; } = null!;

    public DateTime? Fivigencia { get; set; }

    public DateTime? Ffvigencia { get; set; }
}
