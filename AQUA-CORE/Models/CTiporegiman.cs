using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTiporegiman
{
    public int IdtipoRegimen { get; set; }

    public int ClaveTipoComprobante { get; set; }

    public string Descripcion { get; set; } = null!;
}
