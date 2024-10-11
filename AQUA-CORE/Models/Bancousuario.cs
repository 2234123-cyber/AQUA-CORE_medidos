using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Bancousuario
{
    public int IdBancoUsuario { get; set; }

    public int IdUsuario { get; set; }

    public int IdBanco { get; set; }

    public string? CuentaBanco { get; set; }

    public int IdMoneda { get; set; }
}
