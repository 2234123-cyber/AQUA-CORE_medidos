using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CEstacione
{
    public int Idestacion { get; set; }

    public string? Clave { get; set; }

    public string? ClaveId { get; set; }

    public string? Descripcion { get; set; }

    public string? Nacionalidad { get; set; }

    public string? Designador { get; set; }

    public string? Linea { get; set; }

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }
}
