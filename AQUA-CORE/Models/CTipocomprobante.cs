using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CTipocomprobante
{
    public int IdtipoComprobante { get; set; }

    public string ClaveTipoComprobante { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string? ValorMaximo { get; set; }
}
