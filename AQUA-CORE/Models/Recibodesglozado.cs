using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Recibodesglozado
{
    public int Id { get; set; }

    public string? Serie { get; set; }

    public int? Recibo { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdConcepto { get; set; }

    public decimal? Cantidad { get; set; }

    public string? Concepto { get; set; }

    public decimal? Preciounitario { get; set; }

    public decimal? Descuentopesos { get; set; }

    public decimal? Descuentoporcentaje { get; set; }

    public decimal? Importe { get; set; }

    public string? Estado { get; set; }

    public decimal? Totalcondescuento { get; set; }

    public ulong? Llevaiva { get; set; }

    public int? Consumom3 { get; set; }

    public int? M3cobrados { get; set; }

    public string? MesPeriodo { get; set; }

    public int? AnPer { get; set; }

    public ulong? Actual { get; set; }

    public ulong? Anterior { get; set; }

    public int? IdReciboesclavo { get; set; }

    public int? IdCuota { get; set; }

    public int? IdClasificacion { get; set; }
}
