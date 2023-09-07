using System;
using System.Collections.Generic;

namespace AQUA_CORE.Models;

public partial class Usuariomedidorcambio
{
    public int IdusuMed { get; set; }

    public int? Idusuario { get; set; }

    public int? Cuenta { get; set; }

    public decimal NumLec { get; set; }

    public string NodemedidorAnterior { get; set; } = null!;

    public string? IdmarcaAnterior { get; set; }

    public string ModelomedidorAnterior { get; set; } = null!;

    public int AnnofabricacionAnterior { get; set; }

    public string IdDiametroAnterior { get; set; } = null!;

    public int EstadoMedidorAnterior { get; set; }

    public decimal UltimaLectura { get; set; }

    public string? Idmarca { get; set; }

    public string Modelomedidor { get; set; } = null!;

    public int Annofabricacion { get; set; }

    public string IdDiametro { get; set; } = null!;

    public int EstadoMedidor { get; set; }

    public string Diametrotoma { get; set; } = null!;

    public DateOnly FechaCambio { get; set; }

    public string MotivoCambio { get; set; } = null!;

    public decimal LecturaInicial { get; set; }

    public int NoOrden { get; set; }

    public int Iduser { get; set; }
}
