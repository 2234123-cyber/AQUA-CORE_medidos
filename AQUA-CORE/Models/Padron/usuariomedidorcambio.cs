using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class usuariomedidorcambio
{
    public int IDUsuMed { get; set; }

    public int IDUsuario { get; set; }

    public string? CUENTA { get; set; }

    public string? NumLec { get; set; }

    public string? nodemedidorAnterior { get; set; }

    public string? idmarcaAnterior { get; set; }

    public int modelomedidorAnterior { get; set; }

    public string? annofabricacionAnterior { get; set; }

    public int id_DiametroAnterior { get; set; }

    public int EstadoMedidorAnterior { get; set; }

    public int UltimaLectura { get; set; }

    public string? idmarca { get; set; }

    public int modelomedidor { get; set; }

    public int annofabricacion { get; set; }

    public int id_Diametro { get; set; }

    public int EstadoMedidor { get; set; }

    public string? diametrotoma { get; set; }

    public int fecha_Cambio { get; set; }

    public int Motivo_Cambio { get; set; }

    public int LecturaInicial { get; set; }

    public int NoOrden { get; set; }

    public int IDUser { get; set; }

}






