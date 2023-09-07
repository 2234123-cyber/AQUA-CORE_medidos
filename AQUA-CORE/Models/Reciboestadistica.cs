using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Reciboestadistica
{
    public int? Id { get; set; }

    public int? IdRecibomaestro { get; set; }

    public string Serie { get; set; } = null!;

    public int Recibo { get; set; }

    public int? IdComunidad { get; set; }

    public int? IdColonia { get; set; }

    public int? IdCuota { get; set; }

    public int? IdTipousuario { get; set; }

    public int? IdClasificacion { get; set; }

    public decimal? AguaActual { get; set; }

    public decimal? AguaAnteriores { get; set; }

    public decimal? AlcantarilladoActual { get; set; }

    public decimal? AlcantarilladoAnteriores { get; set; }

    public decimal? SaneamientoActual { get; set; }

    public decimal? SaneamientoAnteriores { get; set; }

    public decimal? RecargoActual { get; set; }

    public decimal? RecargoAnteriores { get; set; }

    public decimal? Ivaactual { get; set; }

    public decimal? Ivaanteriores { get; set; }

    public ulong? Esfijo { get; set; }

    public ulong? Esmedido { get; set; }

    public ulong? Esfactibilidad { get; set; }

    public ulong? Esfueradepadron { get; set; }

    public decimal? Virtuales { get; set; }

    public decimal? Pagoanticipado { get; set; }

    public decimal? Montomulta { get; set; }

    public decimal? Montoderechodrenaje { get; set; }

    public decimal? Montogastosdeejecucion { get; set; }
}
