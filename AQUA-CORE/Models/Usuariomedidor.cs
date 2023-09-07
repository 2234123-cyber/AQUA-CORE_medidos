using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Usuariomedidor
{
    public int IdusuMed { get; set; }

    public int? Idusuario { get; set; }

    public int? Cuenta { get; set; }

    public decimal NumLec { get; set; }

    public string Nodemedidor { get; set; } = null!;

    public string? Idmarca { get; set; }

    public string Modelomedidor { get; set; } = null!;

    public int Annofabricacion { get; set; }

    public string IdDiametro { get; set; } = null!;

    public int EstadoMedidor { get; set; }

    public string Diametrotoma { get; set; } = null!;

    public int? Ubmedidor { get; set; }

    public sbyte Altoconsumidor { get; set; }

    public sbyte CamMed { get; set; }

    public int Iduser { get; set; }
}
