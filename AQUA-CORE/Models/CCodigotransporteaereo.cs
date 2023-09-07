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

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
