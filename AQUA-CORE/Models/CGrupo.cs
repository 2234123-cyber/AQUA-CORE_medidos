using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CGrupo
{
    public int Idgrupo { get; set; }

    public string? Descripcion { get; set; }

    public string ClaveGrupo { get; set; } = null!;
}
