using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class usuariomedidor
{
    public int IDUsuMed { get; set; }

    public int IDUsuario { get; set; }

    public string? CUENTA { get; set; }

    public string? NumLec { get; set; }

    public int ultimaLectura { get; set; }

    public string? idmarca { get; set; }

    public string? modelomedidor { get; set; }

    public int annofabricacion { get; set; }

    public string? id_Diametro { get; set; }

    public int EstadoMedidor { get; set; }

    public int diametrotoma { get; set; }

    public string? ubmedidor { get; set; }

    public string? Altoconsumidor { get; set; }

    public int CamMed { get; set; }

    public int IDUser { get; set; }

}




