using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CColonium
{
    public int Idcolonia { get; set; }

    public string CColonia { get; set; } = null!;

    public string CCodigoPostal { get; set; } = null!;

    public string NomAsentamiento { get; set; } = null!;
}
