using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CTipoUsuario
{
    [Required(ErrorMessage = "El campo ID es requerido")]

    public int id { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }
}
