using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CConfigmaritima
{
    public int Idcmaritima { get; set; }

    public string? Clave { get; set; }

    public string? Descripcion { get; set; }

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
