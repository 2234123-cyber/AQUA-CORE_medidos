using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Recibomaestro
{
    public int Id { get; set; }

    public string Serie { get; set; } = null!;

    public int Recibo { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Nombre { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Iva { get; set; }

    public decimal? Total { get; set; }

    public decimal? DescuentoPesos { get; set; }

    public decimal? DescuentoPorcentaje { get; set; }

    public int? IdTipodescuento { get; set; }

    public int? IdCaja { get; set; }

    public int? IdFormaPago { get; set; }

    public ulong? Esusuario { get; set; }

    public string? Observacion { get; set; }

    public string? Estado { get; set; }

    public int? Cuenta { get; set; }

    public DateOnly? Fechaini { get; set; }

    public DateOnly? Fechafinal { get; set; }

    public int? IdFactura { get; set; }

    public string? Seriefactura { get; set; }

    public int? Factura { get; set; }

    public string Usuariosistema { get; set; } = null!;

    public decimal? Basegravable { get; set; }
}
