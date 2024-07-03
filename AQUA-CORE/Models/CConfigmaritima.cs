using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CConfigmaritima
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Idcmaritima { get; set; }

    [Required(ErrorMessage = "El campo Clave es requerido")]
    public string? Clave { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; } = null!;

    [Required(ErrorMessage = "El campo Fecha de Inicio de Vigencia es requerido")]
    public DateTime? Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha Final de Vigencia es requerido")]
    public DateTime? Ffvigencia { get; set; }
}
