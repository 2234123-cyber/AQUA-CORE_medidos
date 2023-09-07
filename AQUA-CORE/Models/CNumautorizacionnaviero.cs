using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CNumautorizacionnaviero
{
    public int Idanaviero { get; set; }

    public string? NumAutorizado { get; set; }

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
