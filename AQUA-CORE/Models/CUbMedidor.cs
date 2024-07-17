using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CUbMedidor
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int IdUbmedidor { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
