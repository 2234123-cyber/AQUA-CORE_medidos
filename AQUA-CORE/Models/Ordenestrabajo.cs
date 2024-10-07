using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Ordenestrabajo
{
    public int id { get; set; }

    public int NoOrden { get; set; }

    public string? Nombre { get; set; }

    public string? Direccion { get; set; }

    public int? Cuenta { get; set; }

    public string? Colonia { get; set; }

    public string? Comunidad { get; set; }

    public string? Municipio { get; set; }

    public int? id_brigada { get; set; }

    public string? Tarea { get; set; }

    public int? idProblema { get; set; }

    public int? id_fuente { get; set; }

    public int? id_ubmedidor { get; set; }

    public int? id_materialcalle { get; set; }

    public int? id_materialbanqueta { get; set; }

    public int? id_materialtoma { get; set; }

    public int? id_departamento { get; set; }

    public int? id_marcamedidor { get; set; }

    public string? ultFechapago { get; set; }

    public decimal? MontodeudaActual { get; set; }

    public string? Resultado { get; set; }

    public string? Observacion { get; set; }

    public DateTime? Fecha { get; set; }

    public DateTime? FechaEjecucion { get; set; }

    public ulong? Esfactibilidad { get; set; }
}
public partial class vordenestrabajo{


}
