using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CClasificacion
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }
}
