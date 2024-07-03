using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CBanco
{
    [Required(ErrorMessage = "El campo ID de Banco es requerido")]
    public int Idbanco { get; set; }

    [Required(ErrorMessage = "El campo Clave del Banco es requerido")]
    public string ClaveBanco { get; set; } = null!;

    [Required(ErrorMessage = "El campo Nombre es requerido")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "El campo Razón Social es requerido")]
    public string? RazonSocial { get; set; }

    [Required(ErrorMessage = "El campo RFC es requerido")]
    public string? Rfc { get; set; }
}
