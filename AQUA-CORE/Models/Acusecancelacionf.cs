using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Acusecancelacionf
{
    public int Idacuse { get; set; }

    public int Idfactura { get; set; }

    public string? Acuse { get; set; }

    public DateTime? Fecha { get; set; }
}
