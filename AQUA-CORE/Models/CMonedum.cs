using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CMonedum
{
    public int Idmoneda { get; set; }

    public string ClaveMoneda { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int NoDecimales { get; set; }

    public int? Variacion { get; set; }
}
