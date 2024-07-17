using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AQUA_CORE.Models;

public partial class CTiporelacion
{
    [Required(ErrorMessage = "El campo ID de Tipo de Relación es requerido")]
    public int IdtipoRelacion { get; set; }

    [Required(ErrorMessage = "El campo Clave de Tipo de Relación es requerido")]
    public string ClaveTipoRelacion { get; set; }

    [Required(ErrorMessage = "El campo Descripción es requerido")]
    public string Descripcion { get; set; } = null!;
}
