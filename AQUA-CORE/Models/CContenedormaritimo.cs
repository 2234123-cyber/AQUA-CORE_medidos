using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CContenedormaritimo
{
    public int Idcmaritimo { get; set; }

    public string ClaveContenedor { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
