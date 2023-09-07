using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CMaterialpeligroso
{
    public int IdmatP { get; set; }

    public string? ClaveMatP { get; set; }

    public string? Descripcion { get; set; }

    public string? Clasediv { get; set; }

    public string? PeligSec { get; set; }

    public string? GrupoEmbEnv { get; set; }

    public string? DispEsp { get; set; }

    public string? CantLim { get; set; }

    public string? CantExp { get; set; }

    public string? Embalaje { get; set; }

    public string? Rig { get; set; }

    public string? Cisternas { get; set; }

    public string? Contenedores { get; set; }

    public DateOnly? FechaIn { get; set; }

    public DateOnly? FechaFin { get; set; }
}
