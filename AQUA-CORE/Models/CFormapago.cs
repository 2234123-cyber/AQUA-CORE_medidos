using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CFormapago
{
    public int IdformaPago { get; set; }

    public string ClaveFormaPago { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
