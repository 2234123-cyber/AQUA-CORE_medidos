using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Bancousuario
{
    public int IdbancoUsuario { get; set; }

    public int Idusuario { get; set; }

    public int Idbanco { get; set; }

    public string? CuentaBanco { get; set; }

    public int Idmoneda { get; set; }
}
