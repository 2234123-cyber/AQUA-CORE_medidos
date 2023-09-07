using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CClaveunidadpeso
{
    public int Idpeso { get; set; }

    public string ClaveUnidad { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Nota { get; set; }

    public DateOnly? Fivigencia { get; set; }

    public DateOnly? Ffvigencia { get; set; }

    public string? Simbolo { get; set; }

    public string Bandera { get; set; } = null!;
}
