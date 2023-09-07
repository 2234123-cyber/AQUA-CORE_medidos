using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CMarcasmedidor
{
    public int IdMarcaMedidor { get; set; }

    public string IdMarca { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int Digitos { get; set; }
}
