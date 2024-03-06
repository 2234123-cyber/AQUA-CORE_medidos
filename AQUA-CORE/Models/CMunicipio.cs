using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CMunicipio
{
    public int Idmunicipio { get; set; }
     
    public string CMunicipio1 { get; set; } = null!;

    public string? CEstado { get; set; }

    public string? Descripcion { get; set; }
}
