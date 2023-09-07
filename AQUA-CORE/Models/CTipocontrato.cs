using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTipocontrato
{
    public int IdtipoContrato { get; set; }

    public int? ClaveTipoContrato { get; set; }

    public string Descripcion { get; set; } = null!;
}
