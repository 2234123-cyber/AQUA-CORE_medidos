using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CClaveprodstcc
{
    public int IdclaveStcc { get; set; }

    public string? Clave { get; set; }

    public string? Descripcion { get; set; }

    public DateTime Fivigencia { get; set; }

    public DateTime Ffvigencia { get; set; }
}
