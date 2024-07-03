using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace AQUA_CORE.Models;

public partial class CFuente
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo Nombre es requerido")]
    public string? Nombre { get; set; }
}
