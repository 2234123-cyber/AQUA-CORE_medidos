using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace AQUA_CORE.Models;

public partial class COrigenrecurso
{
    [Required(ErrorMessage = "El campo Origen de Recurso es requerido")]
    public string COrigenRecurso1 { get; set; } = null!;

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }

    
    public int Int { get; set; }
}
