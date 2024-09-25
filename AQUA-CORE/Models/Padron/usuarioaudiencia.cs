using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class usuarioaudiencia
{
    public int IDUsuFac { get; set; }

    public int IDUsuario { get; set; }

    public string? c_Pais { get; set; }

    public string? c_estado { get; set; }

    public int IDMunicipio { get; set; }

    public int IDLocalidad { get; set; }

    public string? cp { get; set; }

    public int id_colonia { get; set; }

    public int IDVia { get; set; }

    public string? id_calle { get; set; }

    public string? numext { get; set; }

    public string? numint { get; set; }

    public string? telefono { get; set; }
}