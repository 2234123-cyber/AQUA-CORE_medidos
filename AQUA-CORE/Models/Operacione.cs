using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Operacione
{
    public int Id { get; set; }

    public int? Idmenu { get; set; }

    public string? Menu { get; set; }

    public string? Idpermiso { get; set; }
}
