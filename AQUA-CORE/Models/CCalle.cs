using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CCalle
{
    public int Id { get; set; }

    public string IdCalle { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public int NUsuarios { get; set; }
}
