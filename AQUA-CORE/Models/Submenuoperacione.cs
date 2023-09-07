using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Submenuoperacione
{
    public int Id { get; set; }

    public int? Idsubmenu { get; set; }

    public string? Menu { get; set; }

    public string? Idpermiso { get; set; }
}
