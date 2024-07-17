using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace AQUA_CORE.Models;

public partial class CLocalidad
{
    [Required(ErrorMessage = "El campo ID Localidad es requerido")]
    public int Idlocalidad { get; set; }

    [Required(ErrorMessage = "El campo ID Localidad1 es requerido")]
    public string? CLocalidad1 { get; set; }

    [Required(ErrorMessage = "El campo Estado es requerido")]
    public string CEstado { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
