using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CConfigautotransporte
{
    public int IdconfAutoT { get; set; }

    public string ClaveNom { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string NoEjes { get; set; } = null!;

    public string NoLlantas { get; set; } = null!;

    public DateTime FechaIn { get; set; }

    public DateTime FechaFin { get; set; }
}
