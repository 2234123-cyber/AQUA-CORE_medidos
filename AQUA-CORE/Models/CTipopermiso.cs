using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CTipopermiso
{
    public int IdtipoPermiso { get; set; }

    public string? Clave { get; set; }

    public string? Descripcion { get; set; }

    public string? ClaveT { get; set; }

    public DateTime? Fivigencia { get; set; }

    public DateTime? Ffvigencia { get; set; }
}
