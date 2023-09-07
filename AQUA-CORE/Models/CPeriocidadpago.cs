using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CPeriocidadpago
{
    public int IdperiocidadPago { get; set; }

    public string ClavePeriocidad { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
