using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTipoiva
{
    public int IdtipoIva { get; set; }

    public decimal Tasa { get; set; }

    public string Descripcion { get; set; } = null!;
}
