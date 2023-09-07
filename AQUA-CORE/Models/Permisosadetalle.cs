using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Permisosadetalle
{
    public int Id { get; set; }

    public string Permiso { get; set; } = null!;

    public string? IdPermiso { get; set; }
}
