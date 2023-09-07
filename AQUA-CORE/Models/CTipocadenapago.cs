using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTipocadenapago
{
    public int IdtipoCadenaPago { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
