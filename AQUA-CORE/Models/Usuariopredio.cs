using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Usuariopredio
{
    public int IdusuMed { get; set; }

    public int? Idusuario { get; set; }

    public int? Cuenta { get; set; }

    public string? ClavePredial { get; set; }

    public string? CedulaCatastral { get; set; }

    public string Escritura { get; set; } = null!;

    public int EscrituraNo { get; set; }

    public string PredioaNombreDe { get; set; } = null!;

    public int IdEstadoPredio { get; set; }

    public int Iduser { get; set; }
}
