using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Ordenestrabajo
{
    public int Id { get; set; }

    public int NoOrden { get; set; }

    public string? Nombre { get; set; }

    public string? Direccion { get; set; }

    public int? Cuenta { get; set; }

    public string? Colonia { get; set; }

    public string? Comunidad { get; set; }

    public string? Municipio { get; set; }

    public int? IdBrigada { get; set; }

    public string? Tarea { get; set; }

    public int? IdProblema { get; set; }

    public int? IdFuente { get; set; }

    public int? IdUbmedidor { get; set; }

    public int? IdMaterialcalle { get; set; }

    public int? IdMaterialbanqueta { get; set; }

    public int? IdMaterialtoma { get; set; }

    public int? IdDepartamento { get; set; }

    public int? IdMarcamedidor { get; set; }

    public string? UltFechapago { get; set; }

    public decimal? MontodeudaActual { get; set; }

    public string? Resultado { get; set; }

    public string? Observacion { get; set; }

    public DateOnly? Fecha { get; set; }

    public DateOnly? FechaEjecucion { get; set; }

    public ulong? Esfactibilidad { get; set; }
}
