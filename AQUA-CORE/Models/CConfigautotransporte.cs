using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CConfigautotransporte
{
    public int IdconfAutoT { get; set; }

    public string? ClaveNom { get; set; }

    public string? Descripcion { get; set; }

    public string? NoEjes { get; set; }

    public string? NoLlantas { get; set; }

    public DateTime FechaIn { get; set; }

    public DateTime FechaFin { get; set; }
}
