using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Articulo
{
    public int Id { get; set; }

    public string? Clave { get; set; }

    public string? Descripcion { get; set; }

    public int? IdTipoiva { get; set; }

    public int? IdRubro { get; set; }

    public int? IdUnidad { get; set; }

    public int? IdClaveservicio { get; set; }

    public decimal? Precio { get; set; }

    public int? IdFamilia { get; set; }

    public ulong? Articulodelsistema { get; set; }
}
