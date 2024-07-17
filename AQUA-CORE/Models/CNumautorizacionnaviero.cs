using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CNumautorizacionnaviero
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Idanaviero { get; set; }

    [Required(ErrorMessage = "El campo Número Autorizado es requerido")]
    public string NumAutorizado { get; set; }

    [Required(ErrorMessage = "El campo Fecha Inicial de Vigencia es requerido")]
    public DateOnly Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo Fecha Final de Vigencia es requerido")]
    public DateOnly Ffvigencia { get; set; }
}
