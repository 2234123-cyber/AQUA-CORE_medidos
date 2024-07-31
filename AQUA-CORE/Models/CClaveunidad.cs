using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CClaveunidad
{
    [Required(ErrorMessage = "El campo ID es requerido")]
    public int IDClaveUnidad { get; set; }

    [Required(ErrorMessage = "El campo Clave de Unidad es requerido")]
    public string ClaveUnidad { get; set; } = null!;

    [Required(ErrorMessage = "El campo Nombre es requerido")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "El campo Tipo es requerido")]
    public string Tipo { get; set; } = null!;
}
