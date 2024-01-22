using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CContenedormaritimo
{
    public int Idcmaritimo { get; set; }

    public string ClaveContenedor { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateTime? Fivigencia { get; set; }

    public DateTime? Ffvigencia { get; set; }
}
