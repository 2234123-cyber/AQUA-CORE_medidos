using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CCodigotransporteaereo
{
    public int IdtransAereo { get; set; }

    public string Clave { get; set; } = null!;

    public string Nacionalidad { get; set; } = null!;

    public string Aerolinea { get; set; } = null!;

    public string Designador { get; set; } = null!;

    public DateTime Fivigencia { get; set; }

    public DateTime Ffvigencia { get; set; }
}
