using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CDerechosdepaso
{
    public int Idderecho { get; set; }

    public string ClavePaso { get; set; } = null!;

    public string DerechoPaso { get; set; } = null!;

    public string Entre { get; set; } = null!;

    public string Hasta { get; set; } = null!;

    public string OtorgaRecibe { get; set; } = null!;

    public string Concesionario { get; set; } = null!;

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
