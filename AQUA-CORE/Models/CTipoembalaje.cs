using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTipoembalaje
{
    public int Idtembalaje { get; set; }

    public string ClaveDeAsignacion { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
