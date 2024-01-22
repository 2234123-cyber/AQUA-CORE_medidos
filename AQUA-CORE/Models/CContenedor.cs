using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CContenedor
{
    public int Idcontenedor { get; set; }

    public string CColonia { get; set; } = null!;

    public int CCodigoPostal { get; set; }

    public string? NomAsentamiento { get; set; }

    public DateTime? Fivigencia { get; set; }

    public DateTime? Ffvigencia { get; set; }
}
