using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTipoestacion
{
    public int Idtestacion { get; set; }

    public string ClaveEstacion { get; set; } = null!;

    public string DescripcionEstacion { get; set; } = null!;

    public string? ClaveTransporte { get; set; }

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
