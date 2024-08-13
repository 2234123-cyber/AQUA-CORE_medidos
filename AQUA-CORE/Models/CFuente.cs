using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace AQUA_CORE.Models;

public partial class CFuente
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int id { get; set; }

    [Required(ErrorMessage = "El campo Nombre es requerido")]
    public string? NOMBRE { get; set; }
}
