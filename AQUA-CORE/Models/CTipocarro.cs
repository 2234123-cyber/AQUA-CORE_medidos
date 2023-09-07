using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTipocarro
{
    public int IdtipoCarro { get; set; }

    public string? Clave { get; set; }

    public string? TipoCarro { get; set; }

    public string? Descripcion { get; set; }

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
