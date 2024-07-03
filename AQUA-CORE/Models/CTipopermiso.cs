using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CTipopermiso
{
    [Required(ErrorMessage = "El campo ID de Tipo de permiso es requerido")]
    public int IdtipoPermiso { get; set; }

    [Required(ErrorMessage = "El campo Clave es requerido")]
    public string Clave { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; }

    [Required(ErrorMessage = "El campo Clave de Tipo es requerido")]
    public string ClaveT { get; set; }

    [Required(ErrorMessage = "El campo de Fecha Inicial de Vigencia es requerido")]
    public DateTime? Fivigencia { get; set; }

    [Required(ErrorMessage = "El campo de Fecha Final de Vigencia es requerido")]
    public DateTime? Ffvigencia { get; set; }
}
