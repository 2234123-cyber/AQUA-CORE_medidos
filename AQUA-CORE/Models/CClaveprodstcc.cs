using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CClaveprodstcc
{
    public int IdclaveStcc { get; set; }

    public string? Clave { get; set; }

    public string? Descripcion { get; set; }

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
