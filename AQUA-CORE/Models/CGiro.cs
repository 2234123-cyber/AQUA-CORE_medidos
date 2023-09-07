using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CGiro
{
    public int IdcodGir { get; set; }

    public string Codgir { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public decimal NUsuarios { get; set; }

    public decimal ProAnual { get; set; }
}
