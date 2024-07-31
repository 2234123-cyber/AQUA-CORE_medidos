using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class CEstadopredio
{
    [Required(ErrorMessage = "El campo ID Estado es requerido")]
    public int idEstado_Predio { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }
}
