using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTipopermiso
{
    public int IdtipoPermiso { get; set; }

    public string? Clave { get; set; }

    public string? Descripcion { get; set; }

    public string? ClaveT { get; set; }

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
