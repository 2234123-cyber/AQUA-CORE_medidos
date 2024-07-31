using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CMetodopago
{
    public int IDMetodoPago { get; set; }

    public string ClaveMetodoPago { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
