using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Rolesvspermiso
{
    public int Id { get; set; }

    public int? Idrol { get; set; }

    public string? Idpermiso { get; set; }

    public ulong? Permiso { get; set; }
}
