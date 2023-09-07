using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CSubtiporem
{
    public int Idtremolque { get; set; }

    public string ClaveTipoRemolque { get; set; } = null!;

    public string RemoSemi { get; set; } = null!;

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
