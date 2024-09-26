using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class CClaveproductoservicio
{
    public int IDProdServ { get; set; }

    public String ClaveProdServ { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
