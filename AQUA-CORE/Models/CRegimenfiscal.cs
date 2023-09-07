using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CRegimenfiscal
{
    public int IdregimenFiscal { get; set; }

    public int ClaveRegimenFiscal { get; set; }

    public string Descripcion { get; set; } = null!;

    public string AplicaFisica { get; set; } = null!;

    public string AplicaMoral { get; set; } = null!;
}
