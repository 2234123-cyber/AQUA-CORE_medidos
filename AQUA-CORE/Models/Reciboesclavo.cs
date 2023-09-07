using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Reciboesclavo
{
    public int Id { get; set; }

    public string? Serie { get; set; }

    public int? Recibo { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdCocepto { get; set; }

    public decimal? Cantidad { get; set; }

    public string? Concepto { get; set; }

    public decimal? Preciounitario { get; set; }

    public decimal? Descuentopesos { get; set; }

    public decimal? Descuentoporcentaje { get; set; }

    public decimal? Importe { get; set; }

    public string? Estado { get; set; }

    public decimal? Totalcondescuento { get; set; }

    public ulong? Llevaiva { get; set; }

    public int? IdCargo { get; set; }

    public int? IdRecibomaestro { get; set; }
}
