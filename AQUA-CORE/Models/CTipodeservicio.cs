using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTipodeservicio
{
    public int Idtservicio { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
