using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CRiesgopuesto
{
    [Required(ErrorMessage = "El campo Riesgo Puesto es requerido")]
    public int CRiesgoPuesto1 { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string? Descripcion { get; set; }

    [Required(ErrorMessage = "El campo Clave Región es requerido")]
    public int Id { get; set; }
}
