using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Caracteristica
{
    public int Id { get; set; }

    public int Idpresentacion { get; set; }

    public string? Presentacion { get; set; }

    public int? ArticuloIdarticulo { get; set; }

    public ulong? Obsoleto { get; set; }

    public decimal StockMax { get; set; }

    public decimal StockMin { get; set; }
}
